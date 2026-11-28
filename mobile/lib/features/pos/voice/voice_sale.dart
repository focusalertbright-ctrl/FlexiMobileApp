part of '../pos_screen.dart';

/// Selling by voice on the POS screen: the microphone listens, each command changes the bill or takes the payment,
/// the reply is shown and spoken, and (with Keep listening) it listens again until stopped.
mixin _VoiceSale on ConsumerState<PosScreen> {
  List<CartItem> get _cart;
  PosCustomer? get _customer;
  set _customer(PosCustomer? c);
  bool get _usePoints;
  set _usePoints(bool v);
  set _discount(Discount d);
  double _redeemValue(_Setup s, VoucherDraft d);
  _Setup? get _loaded;
  Future<CartItem?> _add(MasterOption p, {required double quantity, required bool small});
  VoucherDraft _draft(_Setup s);
  double _redeemPoints(_Setup s, VoucherDraft beforePoints);
  Future<void> _newSale();

  /// The microphone is on (listening, or about to listen again after a reply).
  bool _voiceOn = false;
  bool _listening = false;
  String _heard = '';
  String? _reply;

  /// How what was heard was taken ("to milk" → Add 2 × milk).
  String? _meant;

  /// A name matched several products: which one, and the quantity said with it.
  List<MasterOption>? _choices;
  SpokenItem? _choosing;

  /// What each voice add put on the bill, for Undo.
  final _added = <(CartItem, double)>[];
  int? _lastBillId;

  /// When something was last said: the microphone listens on through silence, and stops after [_idle] of it.
  DateTime _lastSpeech = DateTime.now();
  static const _idle = Duration(minutes: 2);

  /// Listens that ended at once in a row (the recogniser refusing): stop after a few instead of trying for ever.
  int _quickEnds = 0;

  VoiceSettings get _voice => ref.read(voiceSettingsProvider);
  VoiceEngine? _engineUsed;
  VoiceEngine get _engine => _engineUsed ??= ref.read<VoiceEngine>(voiceEngineProvider);

  /// Stops listening and speaking (from dispose too: only the engine already used, no ref).
  void _stopVoice() {
    _voiceOn = false;
    _engineUsed?.stop();
    _engineUsed?.silence();
  }

  Future<void> _toggleVoice() async {
    if (_voiceOn) {
      setState(() {
        _stopVoice();
        _listening = false;
      });
      return;
    }
    setState(() {
      _voiceOn = true;
      _reply = null;
    });
    _lastSpeech = DateTime.now();
    _quickEnds = 0;
    unawaited(_productList().catchError((_) => const <MasterOption>[])); // ready before the first product is said
    await _listen();
  }

  Future<void> _listen() async {
    if (!_voiceOn || !mounted) return;
    setState(() {
      _listening = true;
      _heard = '';
      _meant = null;
    });
    var handled = false;
    var alternates = const <String>[];
    final began = DateTime.now();
    await _engine.listen(
      locale: _voice.locale,
      onWords: (words, done, others) {
        if (!mounted || handled) return;
        setState(() => _heard = words);
        alternates = others;
        if (done && words.trim().isNotEmpty) {
          handled = true;
          _onHeard(words, others);
        }
      },
      onEnd: (error) async {
        if (!mounted) return;
        setState(() => _listening = false);
        if (handled) return;
        if (error != null) {
          setState(() => _voiceOn = false);
          await _say(error);
        } else if (_heard.trim().isNotEmpty) {
          handled = true;
          await _onHeard(_heard, alternates);
        } else if (!_voiceOn || !_voice.keepListening) {
          setState(() => _voiceOn = false);
        } else if (DateTime.now().difference(_lastSpeech) > _idle) {
          setState(() {
            _voiceOn = false;
            _reply = null;
          });
        } else {
          // Nothing said (or the recogniser restarting): listen on. Ended at once several times: give up.
          final quick = DateTime.now().difference(began) < const Duration(seconds: 1);
          _quickEnds = quick ? _quickEnds + 1 : 0;
          if (_quickEnds >= 5) {
            setState(() => _voiceOn = false);
            return _say('The microphone could not start. Close other apps using it and tap the microphone again.');
          }
          if (quick) await Future<void>.delayed(const Duration(milliseconds: 600));
          await _listen();
        }
      },
    );
  }

  Future<void> _onHeard(String words, List<String> alternates) async {
    _lastSpeech = DateTime.now();
    _quickEnds = 0;
    setState(() => _listening = false);
    try {
      final command = await _understand(words, alternates);
      if (mounted) setState(() => _meant = describeCommand(command));
      await _run(command);
    } catch (e) {
      await _say(errorMessage(e));
    }
    if (!mounted) return;
    if (_voiceOn && _voice.keepListening) {
      await _listen();
    } else {
      setState(() => _voiceOn = false);
    }
  }

  /// The command meant: of the recogniser's guesses (best first), the one that makes most sense here: a command it
  /// knows, with products that are in the product list ("to milk" / "two milk" / "2 milk": the one that finds Milk).
  Future<VoiceCommand> _understand(String words, List<String> alternates) async {
    final guesses = <String>{words.trim(), for (final a in alternates) a.trim()}.where((g) => g.isNotEmpty).take(6).toList();
    final choosing = _choices != null;
    VoiceCommand? best;
    var bestScore = -1.0;
    for (final (i, guess) in guesses.indexed) {
      final c = parseVoice(guess, choosing: choosing);
      var score = switch (c) {
        NotUnderstood() => 0.0,
        AddItems(:final items) => await _itemsFit(items),
        // Removing or changing a product: one on the bill.
        RemoveItem(:final name) || SetQuantity(:final name) => _inCart(name) != null ? 12.0 : 4.0,
        _ => 12.0,
      };
      score -= i * .5; // the recogniser's own order counts
      if (score > bestScore) {
        best = c;
        bestScore = score;
      }
    }
    return best ?? NotUnderstood(words);
  }

  /// How well spoken products fit the product list: 12 each found, 7 each with a choice, 0 not found; the average.
  Future<double> _itemsFit(List<SpokenItem> items) async {
    final products = await _productList();
    if (products.isEmpty) return 10;
    var total = 0.0;
    for (final item in items) {
      final m = bestMatch(item.name, products, name: (o) => o.name, code: (o) => o.code);
      total += m.best != null ? 12 : (m.candidates.isNotEmpty ? 7 : 0);
    }
    return total / items.length;
  }

  /// The replies' language (POS Settings › Tamil replies).
  VoiceTalk get _t => VoiceTalk(_voice.tamilReplies);

  /// Shows [text] and says it (₹ as rupees); done when it has been said, so the microphone does not hear it.
  Future<void> _say(String text) async {
    if (!mounted) return;
    setState(() => _reply = text);
    if (_voice.speak) await _engine.speak(_t.speakable(text), language: _voice.ttsLanguage);
  }

  double _net(_Setup s) => _draft(s).totals(s.settings, taxes: s.taxes, companyState: s.companyState).net;

  String _totalText(_Setup s) => _t.total(_cart.fold<double>(0, (t, i) => t + i.quantity), _net(s));

  /// "The bill is empty." or the items and total.
  String _billNow(_Setup s) => _cart.isEmpty ? _t.billEmpty : _totalText(s);

  Future<void> _run(VoiceCommand command) async {
    final s = _loaded;
    if (s == null) return;
    final t = _t;
    // A name said again while choosing: one of the products offered, if it fits one.
    final choices = _choices;
    if (choices != null && command is AddItems && command.items.length == 1) {
      final m = bestMatch(command.items.single.name, choices, name: (o) => o.name, code: (o) => o.code);
      if (m.best != null) command = Pick(choices.indexOf(m.best!) + 1);
    }
    if (command is! Pick) {
      setState(() {
        _choices = null;
        _choosing = null;
      });
    }
    switch (command) {
      case AddItems(:final items):
        final done = <String>[], problems = <String>[];
        for (final item in items) {
          final r = await _addSpoken(item);
          if (r == null) continue;
          (r.startsWith('!') ? problems : done).add(r.replaceFirst('!', ''));
        }
        if (_choices != null) {
          await _say([if (done.isNotEmpty) t.added(done), ..._choiceQuestion()].join(' '));
        } else {
          await _say([if (done.isNotEmpty) t.added(done), ...problems, if (done.isNotEmpty) _totalText(s)].join(' '));
        }
      case Pick(:final index):
        final c = _choices, item = _choosing;
        if (c == null || item == null) return _say(t.nothingToChoose);
        final i = index == -1 ? c.length - 1 : index - 1;
        if (i < 0 || i >= c.length) return _say(t.sayNumber(c.length));
        setState(() {
          _choices = null;
          _choosing = null;
        });
        final r = await _addChosen(c[i], item);
        await _say(r.startsWith('!') ? r.substring(1) : '${t.added([r])} ${_totalText(s)}');
      case RemoveItem(:final name):
        final item = _inCart(name);
        if (item == null) return _say(_cart.isEmpty ? t.billEmpty : t.notOnBill(name));
        setState(() {
          _cart.remove(item);
          _added.removeWhere((a) => a.$1 == item);
        });
        await _say('${t.removed(item.product.name)} ${_billNow(s)}');
      case SetQuantity(:final name, quantity: final q):
        final item = _inCart(name);
        if (item == null) return _say(t.notOnBill(name));
        setState(() => q <= 0 ? _cart.remove(item) : item.quantity = q);
        await _say(q <= 0 ? t.removed(item.product.name) : '${t.quantitySet(item.product.name, q)} ${_totalText(s)}');
      case UsePoints(:final on):
        await _voicePoints(s, on);
      case GiveDiscount(:final value, :final rupees, :final product):
        await _voiceDiscount(s, value, rupees, product);
      case Undo():
        if (_added.isEmpty) return _say(t.nothingToUndo);
        final (item, q) = _added.removeLast();
        setState(() {
          item.quantity = fxRound(item.quantity - q);
          if (item.quantity <= 0) _cart.remove(item);
        });
        await _say('${t.tookOff(q, item.product.name)} ${_billNow(s)}');
      case ClearBill():
        if (_cart.isEmpty) return _say(t.alreadyEmpty);
        final ok = await _confirm(t.clearTitle, [(t.itemsLabel, quantity(_cart.fold<double>(0, (t, i) => t + i.quantity))), (t.totalLabel, '₹${money(_net(s))}')],
            prompt: t.clearPrompt, yes: t.clear);
        if (ok != Answer.yes) return _say(t.kept);
        setState(() {
          _cart.clear();
          _added.clear();
          _customer = null;
        });
        await _say(t.cleared);
      case Total():
        await _say(_billNow(s));
      case ChooseCustomer(:final query):
        await _voiceCustomer(query);
      case Pay(:final payments):
        await _voicePay(s, payments);
      case PrintBill():
        final id = _lastBillId;
        if (id == null) return _say(t.noBillToPrint);
        await _say(t.printing);
        if (mounted) await printPosBillNow(context, ref, id);
      case Help():
        await _say(t.help);
        if (mounted) showVoiceHelp(context);
      case StopListening():
        setState(() => _voiceOn = false);
        await _say(t.voiceOff);
      case Yes() || No() || SaveAndPrint():
        await _say(_cart.isEmpty ? t.startSale : t.finish(_totalText(s)));
      case NotUnderstood(:final text):
        await _say(t.notUnderstood(text));
    }
  }

  /// "use points" / "no points": as the Use points switch (a chosen customer with points, POS Settings › redeem).
  Future<void> _voicePoints(_Setup s, bool on) async {
    final t = _t;
    if (!on) {
      setState(() => _usePoints = false);
      return _say('${t.pointsNotUsed} ${_billNow(s)}');
    }
    final c = _customer;
    if (c == null) return _say(t.pointsNeedCustomer);
    if (!s.pos.redeem || s.pos.pointValue <= 0) return _say(t.pointsOff);
    if (c.points <= 0) return _say(t.noPoints(c.name));
    if (_cart.isEmpty) return _say(t.sayProductFirst);
    setState(() => _usePoints = true);
    final worth = _redeemValue(s, _draft(s)..footer.remove(1));
    await _say('${t.pointsUsed(fxRound(worth / s.pos.pointValue), worth)} ${_totalText(s)}');
  }

  /// "discount 10 percent" (the bill), "discount 5 rupees on milk" (a line), "no discount": as the screen's discounts,
  /// where POS Settings allow them.
  Future<void> _voiceDiscount(_Setup s, double value, bool rupees, String product) async {
    final t = _t;
    if (_cart.isEmpty) return _say(t.sayProductFirst);
    if (!rupees && value > 100) return _say(t.atMost100);
    final d = value <= 0 ? const Discount() : Discount(value, rupees);
    if (product.isEmpty) {
      if (!s.pos.billDiscount) return _say(t.billDiscountOff);
      setState(() => _discount = d);
      if (!d.given) return _say('${t.discountRemoved()} ${_totalText(s)}');
      final off = double.tryParse(_draft(s).footer[0] ?? '') ?? 0;
      return _say('${t.discountGiven(d.label, off)} ${_totalText(s)}');
    }
    if (!s.pos.lineDiscount) return _say(t.lineDiscountOff);
    final item = _inCart(product);
    if (item == null) return _say(t.notOnBill(product));
    setState(() => item.discount = d);
    if (!d.given) return _say('${t.discountRemoved(item.product.name)} ${_totalText(s)}');
    await _say('${t.discountGiven(d.label, d.of(item.gross), item.product.name)} ${_totalText(s)}');
  }

  List<String> _choiceQuestion() => _t.which(_choosing!.name, [for (final o in _choices!) o.name]);

  CartItem? _inCart(String name) => bestMatch(name, _cart, name: (c) => c.product.name).best;

  /// Puts what was said on the bill: "2 × Milk" when added, "!..." for a problem, null when asked "which one?".
  Future<String?> _addSpoken(SpokenItem item) async {
    final found = await _findProducts(item.name);
    final m = bestMatch(item.name, found, name: (o) => o.name, code: (o) => o.code);
    if (m.best != null) return _addChosen(m.best!, item);
    if (m.candidates.isEmpty) return '!${_t.notFound(item.name)}';
    if (_choices != null) return '!${_t.several(item.name)}';
    setState(() {
      _choices = m.candidates;
      _choosing = item;
    });
    return null;
  }

  Future<String> _addChosen(MasterOption p, SpokenItem item) async {
    final before = _cart.where((c) => c.product.id == p.id).firstOrNull?.quantity ?? 0;
    final line = await _add(p, quantity: item.quantity, small: item.small);
    if (line == null) return '!${_t.couldNotAdd(p.name)}';
    final added = fxRound(line.quantity - before);
    _added.add((line, added));
    final text = _t.item(added, line.unit?.name ?? '', line.product.name);
    return line.rate == 0 ? '$text. ${_t.noRate(line.product.name)}' : text;
  }

  /// Every product, loaded once when the microphone is first used: spoken names are matched in it on the phone, by
  /// spelling and by sound (a name said in Tamil script, "பிரெட்" → "piret", or heard a letter wrong).
  Future<List<MasterOption>>? _catalog;
  static const _catalogMost = 5000;

  Future<List<MasterOption>> _productList() {
    final loading = _catalog ??= ref.read(productRepositoryProvider).search('', limit: _catalogMost);
    loading.catchError((_) {
      _catalog = null; // try again next time
      return const <MasterOption>[];
    });
    return loading;
  }

  /// Products for a spoken name: the whole product list; in a very large one, by the name and by its longer words
  /// from the server, else the list loaded.
  Future<List<MasterOption>> _findProducts(String name) async {
    final all = await _productList();
    if (all.isNotEmpty && all.length < _catalogMost) return all;
    final products = ref.read(productRepositoryProvider);
    final found = await products.search(name, limit: 30);
    if (found.isNotEmpty) return found;
    final words = name.split(' ').where((w) => w.length >= 3).toList()..sort((a, b) => b.length.compareTo(a.length));
    final seen = <int>{}, out = <MasterOption>[];
    for (final w in words.take(3)) {
      for (final p in await products.search(w, limit: 15)) {
        if (seen.add(p.id)) out.add(p);
      }
    }
    if (out.isNotEmpty && bestMatch(name, out, name: (o) => o.name, code: (o) => o.code).candidates.isNotEmpty) return out;
    return all;
  }

  Future<void> _voiceCustomer(String query) async {
    final found = await ref.read(posRepositoryProvider).customers(query);
    final digits = RegExp(r'^\d+$').hasMatch(query);
    PosCustomer? pick;
    if (digits) {
      pick = found.where((c) => c.mobile.replaceAll(RegExp(r'\D'), '').endsWith(query)).firstOrNull ?? (found.length == 1 ? found.single : null);
    } else {
      pick = bestMatch(query, found, name: (c) => c.name).best;
    }
    if (pick == null) {
      return _say(found.isEmpty
          ? (digits ? _t.noCustomerMobile(query.split('').join(' ')) : _t.noCustomerName(query))
          : _t.manyCustomers(found.length, query));
    }
    setState(() => _customer = pick);
    await _say(_t.customer(pick.name, pick.points));
  }

  /// Takes the payment said ("cash", "cash 500", "UPI 200 cash rest", "credit") and saves the sale: the same checks as
  /// the payment sheet, then the bill read out with "Save, or save and print?", then the sale done with the change.
  Future<void> _voicePay(_Setup s, List<SpokenPayment> said) async {
    final t = _t;
    if (_cart.isEmpty) return _say(t.sayProductFirst);
    final walkIn = _customer == null;
    for (final p in said) {
      if (p.mode == PayMode.coupon) return _say(t.couponNeedsNumber);
      if (p.mode == PayMode.credit && walkIn) return _say(t.creditNeedsCustomer);
      if (!s.pos.takes(p.mode)) return _say(t.noAccount(p.mode));
    }
    if (said.where((p) => p.amount == null).length > 1) return _say(t.eachAmount);
    if (!await ensureCanEnter(context) || !mounted) return;
    final bill = _draft(s);
    final net = bill.totals(s.settings, taxes: s.taxes, companyState: s.companyState).net;
    if (net <= 0) return _say(t.zeroBill);
    final redeem = _usePoints ? _redeemPoints(s, _draft(s)..footer.remove(1)) : 0.0;
    final given = fxRound(said.fold<double>(0, (t, p) => t + (p.amount ?? 0)));
    final payments = [
      for (final p in said)
        if ((p.amount ?? fxRound(net - given)) > 0) Payment(p.mode, amount: p.amount ?? fxRound(net - given)),
    ];
    final problem = paymentProblem(payments, net, walkIn: walkIn);
    if (problem != null) return _say(t.problem(problem));
    final covered = fxRound(payments.fold<double>(0, (t, p) => t + p.amount));
    final change = covered > net ? fxRound(covered - net) : 0.0;
    final credit = fxRound(payments.where((p) => p.mode == PayMode.credit).fold<double>(0, (t, p) => t + p.amount));

    String? warning;
    final customer = _customer;
    if (credit > 0 && customer != null) {
      final c = await ref.read(posRepositoryProvider).customerCredit(customer.id);
      if (c.limit > 0 && c.outstanding + credit > c.limit + .005) warning = t.overLimit(c.limit, c.outstanding + credit - c.limit, c.outstanding);
    }
    final discountOff = double.tryParse(bill.footer[0] ?? '') ?? 0;
    final pointsOff = double.tryParse(bill.footer[1] ?? '') ?? 0;
    final lines = [
      if (discountOff > 0) (t.discountLabel, '−₹${money(discountOff)}'),
      if (pointsOff > 0) (t.pointsLabel, '−₹${money(pointsOff)}'),
      (t.billLabel, '₹${money(net)}'),
      for (final p in payments) (t.mode(p.mode), '₹${money(p.amount)}'),
      if (change > 0) (t.giveBackLabel, '₹${money(change)}'),
    ];
    // The payment mode said: read the bill out and ask "Save, or save and print?".
    final prompt = [
      t.bill(net),
      for (final p in payments) t.paid(p.mode, p.amount),
      if (change > 0) t.giveBack(change),
      ?warning,
      t.saveOrPrint,
    ].join(' ');
    final choice = await _confirm(t.saveTitle, lines, prompt: prompt, warning: warning, yes: t.save, offerPrint: true);
    if (choice == null || choice == Answer.no) return _say(t.notSaved);
    if (!mounted) return;
    final answer = await savePosBill(context, ref.read(posRepositoryProvider), bill, payments, redeemPoints: redeem);
    if (answer == null) return _say(t.notSaved);
    final (r, saved) = answer;
    if (saved == null) return _say(r.summary);
    _lastBillId = saved.id;
    _added.clear();
    final name = _customer?.name;
    setState(() => _reply = t.savedShort(saved.number));
    if (!mounted) return;
    await showDialog<void>(
        context: context, barrierDismissible: false, builder: (_) => SaleDone(result: saved, customer: name, voice: true, print: choice == Answer.print));
    if (mounted) await _newSale();
  }

  Future<Answer?> _confirm(String title, List<(String, String)> lines,
      {required String prompt, String? warning, required String yes, bool offerPrint = false}) {
    // The dialog listens for itself: the screen's microphone waits.
    _engine.stop();
    setState(() => _listening = false);
    return showDialog<Answer>(
      context: context,
      barrierDismissible: false,
      builder: (_) => VoiceConfirm(title: title, lines: lines, prompt: prompt, warning: warning, yes: yes, offerPrint: offerPrint),
    );
  }

  /// The microphone button, beside Pay.
  Widget _micButton(BuildContext context) {
    final scheme = Theme.of(context).colorScheme;
    return Tooltip(
      message: _voiceOn ? 'Stop listening' : 'Sell by voice (hold for the commands)',
      child: GestureDetector(
        onLongPress: () => showVoiceHelp(context),
        child: SizedBox.square(
          dimension: 56,
          child: IconButton.filled(
            key: const Key('posMic'),
            style: IconButton.styleFrom(
              backgroundColor: _voiceOn ? scheme.error : scheme.secondaryContainer,
              foregroundColor: _voiceOn ? scheme.onError : scheme.onSecondaryContainer,
              shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
            ),
            onPressed: _toggleVoice,
            icon: Icon(_voiceOn ? (_listening ? Icons.mic : Icons.more_horiz) : Icons.mic_none, size: 28),
          ),
        ),
      ),
    );
  }

  /// What was heard and the reply, with the products to choose from; hidden until the microphone is first used.
  Widget _voicePanel(BuildContext context) {
    if (!_voiceOn && _reply == null && _heard.isEmpty) return const SizedBox.shrink();
    final theme = Theme.of(context);
    final scheme = theme.colorScheme;
    final choices = _choices;
    return Container(
      key: const Key('posVoicePanel'),
      width: double.infinity,
      margin: const EdgeInsets.only(bottom: 8),
      padding: const EdgeInsets.fromLTRB(12, 8, 4, 8),
      decoration: BoxDecoration(color: scheme.secondaryContainer.withValues(alpha: .6), borderRadius: BorderRadius.circular(14)),
      child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
        Row(children: [
          Icon(_listening ? Icons.graphic_eq : Icons.record_voice_over_outlined, size: 18, color: _listening ? scheme.error : scheme.onSecondaryContainer),
          const SizedBox(width: 8),
          Expanded(
            child: Text(
              _listening ? (_heard.isEmpty ? 'Listening… say "2 milk" or "pay cash"' : _heard) : (_heard.isEmpty ? 'Voice' : '“$_heard”'),
              key: const Key('posHeard'),
              maxLines: 2,
              overflow: TextOverflow.ellipsis,
              style: theme.textTheme.bodyMedium?.copyWith(fontStyle: _listening ? FontStyle.italic : null),
            ),
          ),
          IconButton(
            tooltip: 'Close',
            visualDensity: VisualDensity.compact,
            icon: const Icon(Icons.close, size: 18),
            onPressed: () => setState(() {
              _stopVoice();
              _listening = false;
              _heard = '';
              _reply = null;
              _choices = null;
            }),
          ),
        ]),
        if (_meant != null && !_listening)
          Padding(
            padding: const EdgeInsets.only(left: 26, right: 8),
            child: Text('→ $_meant', key: const Key('posMeant'), style: theme.textTheme.bodySmall?.copyWith(color: scheme.primary)),
          ),
        if (_reply != null)
          Padding(
            padding: const EdgeInsets.only(left: 26, right: 8),
            child: Text(_reply!, key: const Key('posReply'), style: theme.textTheme.bodyMedium?.copyWith(fontWeight: FontWeight.w600)),
          ),
        if (choices != null)
          Padding(
            padding: const EdgeInsets.only(left: 26, top: 6, right: 8),
            child: Wrap(spacing: 6, runSpacing: 4, children: [
              for (final (i, o) in choices.indexed)
                ActionChip(
                  key: Key('posChoice-${o.id}'),
                  avatar: CircleAvatar(child: Text('${i + 1}')),
                  label: Text(o.name),
                  onPressed: () => _run(Pick(i + 1)),
                ),
            ]),
          ),
      ]),
    );
  }
}

/// Speaks [prompt] (when replies are spoken) and listens once: what was said as commands, one for each of the
/// recogniser's guesses (best first); empty for nothing said.
Future<List<VoiceCommand>> askByVoice(WidgetRef ref, String prompt) async {
  final settings = ref.read(voiceSettingsProvider), engine = ref.read(voiceEngineProvider);
  if (settings.speak && prompt.isNotEmpty) await engine.speak(VoiceTalk(settings.tamilReplies).speakable(prompt), language: settings.ttsLanguage);
  final heard = Completer<List<String>>();
  var words = <String>[];
  await engine.listen(
    locale: settings.locale,
    onWords: (w, done, others) {
      words = [w, ...others];
      if (done && !heard.isCompleted) heard.complete(words);
    },
    onEnd: (_) {
      if (!heard.isCompleted) heard.complete(words);
    },
  );
  return [for (final w in await heard.future) if (w.trim().isNotEmpty) parseVoice(w)];
}

/// Of [said] (askByVoice), the first command that is one of [T]...: what the cashier meant among the guesses.
VoiceCommand? firstOf(List<VoiceCommand> said, bool Function(VoiceCommand) wanted) => said.where(wanted).firstOrNull;

/// The answer to [VoiceConfirm]: no, yes (Save), or Save & Print.
enum Answer { no, yes, print }

/// "Save the sale?" (or "Clear the bill?") with the figures: answered by voice or by tapping. [offerPrint]: Save and
/// Save & Print ("save" / "yes", "save and print" / "print").
class VoiceConfirm extends ConsumerStatefulWidget {
  const VoiceConfirm({super.key, required this.title, required this.lines, required this.prompt, required this.yes, this.warning, this.offerPrint = false});

  final String title, prompt, yes;
  final List<(String, String)> lines;
  final String? warning;
  final bool offerPrint;

  @override
  ConsumerState<VoiceConfirm> createState() => _VoiceConfirmState();
}

class _VoiceConfirmState extends ConsumerState<VoiceConfirm> {
  late final VoiceEngine _engine = ref.read(voiceEngineProvider);
  late final VoiceTalk _t = VoiceTalk(ref.read(voiceSettingsProvider).tamilReplies);
  bool _asking = true;

  @override
  void initState() {
    super.initState();
    _engine;
    _ask();
  }

  @override
  void dispose() {
    _engine.stop();
    _engine.silence();
    super.dispose();
  }

  /// Listens for the answer: through silence for up to a minute, asking again (twice) when what was said is unclear.
  Future<void> _ask() async {
    final until = DateTime.now().add(const Duration(minutes: 1));
    var prompt = widget.prompt, unclear = 0;
    while (mounted && unclear < 3 && DateTime.now().isBefore(until)) {
      final said = await askByVoice(ref, prompt);
      if (!mounted) return;
      prompt = '';
      if (said.isEmpty) continue; // nothing said: listen on
      final answer = firstOf(said, (c) => c is Yes || c is No || c is StopListening || c is ClearBill || (widget.offerPrint && (c is SaveAndPrint || c is PrintBill)));
      if (answer is SaveAndPrint || answer is PrintBill) return Navigator.pop(context, Answer.print);
      if (answer is Yes) return Navigator.pop(context, Answer.yes);
      if (answer != null) return Navigator.pop(context, Answer.no);
      unclear++;
      prompt = _t.askAgain(widget.offerPrint);
    }
    if (mounted) setState(() => _asking = false);
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return AlertDialog(
      key: const Key('voiceConfirm'),
      icon: Icon(widget.warning != null ? Icons.warning_amber_rounded : Icons.record_voice_over_outlined, size: 32),
      title: Text(widget.title),
      content: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        for (final (label, value) in widget.lines)
          Padding(
            padding: const EdgeInsets.symmetric(vertical: 3),
            child: Row(children: [
              Expanded(child: Text(label, style: theme.textTheme.titleMedium)),
              Text(value, style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w800)),
            ]),
          ),
        if (widget.warning != null)
          Padding(padding: const EdgeInsets.only(top: 8), child: Text(widget.warning!, style: TextStyle(color: theme.colorScheme.error))),
        const SizedBox(height: 12),
        Row(children: [
          Icon(_asking ? Icons.mic : Icons.mic_off_outlined, size: 18, color: theme.colorScheme.onSurfaceVariant),
          const SizedBox(width: 6),
          Expanded(
            child: Text(_asking ? _t.hint(widget.offerPrint) : _t.tapAnswer,
                style: theme.textTheme.bodySmall),
          ),
        ]),
        if (widget.offerPrint) ...[
          const SizedBox(height: 16),
          SaleButtons(
            saveAndPrint: () => Navigator.pop(context, Answer.print),
            save: () => Navigator.pop(context, Answer.yes),
            back: () => Navigator.pop(context, Answer.no),
            saveLabel: widget.yes,
            saveAndPrintLabel: _t.savePrint,
            backLabel: _t.cancel,
            keys: const (print: Key('voicePrint'), save: Key('voiceYes'), back: Key('voiceNo')),
          ),
        ],
      ]),
      // Save the sale: its buttons in the content, full width (three in a row do not fit).
      actions: widget.offerPrint
          ? null
          : [
              TextButton(key: const Key('voiceNo'), onPressed: () => Navigator.pop(context, Answer.no), child: Text(_t.no)),
              FilledButton(key: const Key('voiceYes'), onPressed: () => Navigator.pop(context, Answer.yes), child: Text(widget.yes)),
            ],
    );
  }
}

/// What can be said, with examples.
void showVoiceHelp(BuildContext context) => showModalBottomSheet<void>(
      context: context,
      isScrollControlled: true,
      showDragHandle: true,
      builder: (c) {
        final theme = Theme.of(c);
        Widget group(IconData icon, String title, List<String> says) => ListTile(
              leading: Icon(icon),
              title: Text(title, style: const TextStyle(fontWeight: FontWeight.w700)),
              subtitle: Text(says.map((s) => '“$s”').join('\n')),
            );
        return SizedBox(
          height: MediaQuery.of(c).size.height * .8,
          child: ListView(padding: const EdgeInsets.only(bottom: 24), children: [
            Padding(
              padding: const EdgeInsets.fromLTRB(16, 0, 16, 4),
              child: Text('Selling by voice', style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700)),
            ),
            Padding(
              padding: const EdgeInsets.fromLTRB(16, 0, 16, 8),
              child: Text('Tap the microphone and speak in English; say product names as they are saved. Tap it again to stop.',
                  style: theme.textTheme.bodySmall),
            ),
            group(Icons.add_shopping_cart, 'Add products', ['2 milk and 3 bread', 'milk 2', 'sugar 1 kg', 'half kg dal', '500 grams tea']),
            group(Icons.touch_app_outlined, 'When several products match', ['first  ·  second  ·  number 3', 'or say more of the name']),
            group(Icons.edit_outlined, 'Change the bill', ['remove milk', 'undo', 'milk quantity 5', 'change bread to 3', 'clear bill']),
            group(Icons.person_search_outlined, 'Customer', ['customer 98765 43210', 'customer Ravi']),
            group(Icons.loyalty_outlined, 'Points (a chosen customer)', ['use points', 'no points']),
            group(Icons.percent, 'Discount (where POS Settings allow)', ['discount 10 percent', 'discount 50 rupees', 'discount 5 percent on milk', 'milk discount 10 rupees', 'no discount  ·  no discount on milk']),
            group(Icons.payments_outlined, 'Take the payment', ['pay cash', 'cash 500  (gives the change)', 'UPI  ·  card  ·  GPay', 'UPI 200 cash rest', 'credit  (a chosen customer)']),
            group(Icons.save_outlined, 'Then save', ['save', 'save and print']),
            group(Icons.translate, 'In Tamil (Voice settings › தமிழ்)', ['ரெண்டு பால், மூணு பிரெட்', 'பால் நீக்கு  ·  மொத்தம்', 'கேஷ்ல 500  ·  ஜிபே  ·  மீதி கேஷ்', 'புள்ளி பயன்படுத்து  ·  10 சதவீதம் தள்ளுபடி', 'சேவ்  ·  சேவ் பண்ணி பிரிண்ட்']),
            group(Icons.print_outlined, 'Other', ['total', 'print', 'help', 'stop']),
            Padding(
              padding: const EdgeInsets.fromLTRB(16, 8, 16, 0),
              child: OutlinedButton.icon(
                onPressed: () {
                  Navigator.pop(c);
                  Navigator.of(context).push(MaterialPageRoute(builder: (_) => const VoiceSettingsScreen()));
                },
                icon: const Icon(Icons.settings_voice_outlined),
                label: const Text('Voice settings'),
              ),
            ),
          ]),
        );
      },
    );
