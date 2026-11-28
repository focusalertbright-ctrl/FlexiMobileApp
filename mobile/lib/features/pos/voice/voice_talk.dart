import '../../../core/format.dart';
import '../pos_repository.dart';

/// What voice POS says and shows, in English or Tamil (POS Settings › Tamil replies). Amounts are written ₹1,280.00
/// and said as rupees by [speakable].
class VoiceTalk {
  const VoiceTalk(this.tamil);

  final bool tamil;

  String _(String english, String tamil) => this.tamil ? tamil : english;

  String mode(PayMode m) => tamil
      ? switch (m) {
          PayMode.cash => 'கேஷ்',
          PayMode.upi => 'யுபிஐ',
          PayMode.card => 'கார்டு',
          PayMode.other => 'மற்றவை',
          PayMode.coupon => 'கூப்பன்',
          PayMode.credit => 'கடன்',
        }
      : m.label;

  // The bill.
  String item(double q, String unit, String name) =>
      (tamil ? '$name ${quantity(q)} $unit' : '${quantity(q)} $unit $name').replaceAll(RegExp(r'\s+'), ' ').trim();
  String added(List<String> items) => _('Added ${items.join(', ')}.', '${items.join(', ')} சேர்க்கப்பட்டது.');
  String total(double items, double net) => _('${quantity(items)} item${items == 1 ? '' : 's'}, total ₹${money(net)}.',
      '${quantity(items)} பொருட்கள், மொத்தம் ₹${money(net)}.');
  String get billEmpty => _('The bill is empty.', 'பில் காலியாக உள்ளது.');
  String get alreadyEmpty => _('The bill is already empty.', 'பில் ஏற்கனவே காலியாக உள்ளது.');
  String notOnBill(String name) => _('$name is not on the bill.', '$name பில்லில் இல்லை.');
  String removed(String name) => _('Removed $name.', '$name நீக்கப்பட்டது.');
  String quantitySet(String name, double q) => _('$name: ${quantity(q)}.', '$name: ${quantity(q)}.');
  String get nothingToUndo => _('Nothing to undo.', 'திரும்பப் பெற எதுவும் இல்லை.');
  String tookOff(double q, String name) => _('Took off ${quantity(q)} $name.', '$name ${quantity(q)} குறைக்கப்பட்டது.');
  String get clearTitle => _('Clear the bill?', 'பில்லை அழிக்கவா?');
  String get clearPrompt => _('Clear the bill? Say yes or no.', 'பில்லை அழிக்கவா? ஆமாம் அல்லது வேண்டாம் என்று சொல்லுங்கள்.');
  String get clear => _('Clear', 'அழி');
  String get itemsLabel => _('Items', 'பொருட்கள்');
  String get totalLabel => _('Total', 'மொத்தம்');
  String get kept => _('The bill is kept.', 'பில் அப்படியே உள்ளது.');
  String get cleared => _('Bill cleared.', 'பில் அழிக்கப்பட்டது.');
  String get noBillToPrint => _('No bill to print yet.', 'அச்சிட இன்னும் பில் இல்லை.');
  String get printing => _('Printing.', 'அச்சிடப்படுகிறது.');
  String get help => _('For example: 2 milk and 3 bread. Remove milk. Customer and the mobile number. Use points. Discount 10 percent. Pay cash, or cash 500. Print.',
      'உதாரணமாக: ரெண்டு பால், மூணு பிரெட். பால் நீக்கு. கஸ்டமர் மற்றும் மொபைல் நம்பர். கேஷ், அல்லது கேஷ் 500. பிரிண்ட்.');
  String get voiceOff => _('Voice off.', 'குரல் நிறுத்தப்பட்டது.');
  String get startSale => _('Say a product to start the sale.', 'விற்பனையைத் தொடங்க ஒரு பொருளின் பெயரைச் சொல்லுங்கள்.');
  String finish(String total) =>
      _('Say pay cash, UPI, card or credit to finish. $total', 'முடிக்க கேஷ், யுபிஐ, கார்டு அல்லது கடன் என்று சொல்லுங்கள். $total');
  String notUnderstood(String text) =>
      _('Sorry, "$text" was not understood. Say help to hear the commands.', 'மன்னிக்கவும், "$text" புரியவில்லை. கட்டளைகளுக்கு உதவி என்று சொல்லுங்கள்.');

  // Products.
  String get nothingToChoose => _("There's nothing to choose.", 'தேர்வு செய்ய எதுவும் இல்லை.');
  String sayNumber(int most) => _('Say a number from 1 to $most.', '1 முதல் $most வரை ஒரு எண்ணைச் சொல்லுங்கள்.');
  List<String> which(String name, List<String> options) => [
        _('Which $name?', 'எந்த $name?'),
        for (final (i, o) in options.indexed) '${i + 1}: $o.',
        _('Say the number.', 'எண்ணைச் சொல்லுங்கள்.'),
      ];
  String notFound(String name) => _('$name was not found.', '$name கிடைக்கவில்லை.');
  String several(String name) =>
      _('Several products are called $name: say it again with more of its name.', '$name என்ற பெயரில் பல பொருட்கள் உள்ளன: முழுப் பெயரையும் சொல்லுங்கள்.');
  String couldNotAdd(String name) => _('$name could not be added.', '$name சேர்க்க முடியவில்லை.');
  String noRate(String name) => _('$name has no rate: tap its price to enter one', '$name க்கு விலை இல்லை: விலையைத் தட்டி உள்ளிடவும்');

  // The customer.
  String noCustomerMobile(String digits) => _('No customer with mobile $digits. Tap the customer to add a new one.',
      '$digits என்ற மொபைல் எண்ணில் வாடிக்கையாளர் இல்லை. புதியவரைச் சேர்க்க வாடிக்கையாளரைத் தட்டவும்.');
  String noCustomerName(String name) => _('No customer called $name. Tap the customer to add a new one.',
      '$name என்ற பெயரில் வாடிக்கையாளர் இல்லை. புதியவரைச் சேர்க்க வாடிக்கையாளரைத் தட்டவும்.');
  String manyCustomers(int n, String q) =>
      _('$n customers match $q. Say the mobile number.', '$q க்கு $n வாடிக்கையாளர்கள் உள்ளனர். மொபைல் எண்ணைச் சொல்லுங்கள்.');
  String customer(String name, double points) => tamil
      ? 'வாடிக்கையாளர் $name${points > 0 ? ', ${quantity(points)} புள்ளிகள்' : ''}.'
      : 'Customer $name${points > 0 ? ', ${quantity(points)} points' : ''}.';

  // Points and discounts.
  String get pointsNeedCustomer => _('Choose the customer first: say customer and the mobile number.',
      'முதலில் வாடிக்கையாளரைத் தேர்வு செய்யுங்கள்: கஸ்டமர் மற்றும் மொபைல் நம்பர் சொல்லுங்கள்.');
  String get pointsOff => _('Points cannot be used: switch on redeeming in POS Settings.',
      'புள்ளிகளைப் பயன்படுத்த முடியாது: POS Settings-இல் ரிடீம் ஆன் செய்யுங்கள்.');
  String noPoints(String name) => _('$name has no points.', '$name க்கு புள்ளிகள் இல்லை.');
  String pointsUsed(double points, double worth) =>
      _('Using ${quantity(points)} points, ₹${money(worth)} off.', '${quantity(points)} புள்ளிகள் பயன்படுத்தப்பட்டது, ₹${money(worth)} குறைப்பு.');
  String get pointsNotUsed => _('Points not used.', 'புள்ளிகள் பயன்படுத்தப்படவில்லை.');
  String get billDiscountOff => _('Overall discount is off in POS Settings.', 'மொத்த தள்ளுபடி POS Settings-இல் ஆஃப் செய்யப்பட்டுள்ளது.');
  String get lineDiscountOff => _('Line discount is off in POS Settings.', 'பொருள் தள்ளுபடி POS Settings-இல் ஆஃப் செய்யப்பட்டுள்ளது.');
  String get atMost100 => _('A discount is at most 100 percent.', 'தள்ளுபடி அதிகபட்சம் 100 சதவீதம்.');
  String discountGiven(String label, double off, [String product = '']) => product.isEmpty
      ? _('Discount $label, ₹${money(off)} off.', 'தள்ளுபடி $label, ₹${money(off)} குறைப்பு.')
      : _('$product: discount $label, ₹${money(off)} off.', '$product: தள்ளுபடி $label, ₹${money(off)} குறைப்பு.');
  String discountRemoved([String product = '']) => product.isEmpty
      ? _('Discount removed.', 'தள்ளுபடி நீக்கப்பட்டது.')
      : _('$product: discount removed.', '$product: தள்ளுபடி நீக்கப்பட்டது.');
  String get discountLabel => _('Discount', 'தள்ளுபடி');
  String get pointsLabel => _('Points used', 'புள்ளிகள்');

  // The payment.
  String get sayProductFirst => _('The bill is empty. Say a product first.', 'பில் காலியாக உள்ளது. முதலில் ஒரு பொருளைச் சொல்லுங்கள்.');
  String get couponNeedsNumber => _('A coupon needs its number: tap Pay for a coupon.', 'கூப்பனுக்கு அதன் எண் தேவை: Pay பொத்தானைத் தட்டவும்.');
  String get creditNeedsCustomer => _('Credit needs a customer: say customer and the mobile number first.',
      'கடனுக்கு வாடிக்கையாளர் தேவை: முதலில் கஸ்டமர் மற்றும் மொபைல் நம்பரைச் சொல்லுங்கள்.');
  String noAccount(PayMode m) => _('${mode(m)} has no account in POS Settings.', '${mode(m)} க்கு POS Settings-இல் கணக்கு இல்லை.');
  String get eachAmount => _('Say the amount of each payment, for example: UPI 200, cash the rest.',
      'ஒவ்வொரு தொகையையும் சொல்லுங்கள், உதாரணமாக: யுபிஐ 200, மீதி கேஷ்.');
  String get zeroBill => _('The bill total is zero.', 'பில் மொத்தம் பூஜ்ஜியம்.');

  /// A payment problem (paymentProblem, in English) in the reply language.
  String problem(String english) {
    if (!tamil) return english;
    final still = RegExp(r'^(₹[\d,.]+) is still to pay').firstMatch(english);
    if (still != null) {
      return english.contains('walk-in')
          ? '${still[1]} இன்னும் செலுத்த வேண்டும்: வாக்-இன் விற்பனைக்கு முழுத் தொகையும் செலுத்த வேண்டும்.'
          : '${still[1]} இன்னும் செலுத்த வேண்டும்: இன்னொரு தொகை அல்லது கடனைச் சேர்க்கவும்.';
    }
    if (english.startsWith('The payments are more')) return 'தொகை பில்லை விட அதிகம்: கடனைக் குறைக்கவும்.';
    if (english.startsWith('Change can only')) return 'மீதிப் பணத்தை கேஷிலிருந்து மட்டுமே திருப்பித் தர முடியும். மற்ற தொகைகளைக் குறைக்கவும்.';
    if (english.startsWith('Enter the coupon')) return 'கூப்பன் எண்ணை உள்ளிடவும்.';
    return english;
  }

  String overLimit(double limit, double over, double outstanding) => _(
      'Over the credit limit of ₹${money(limit)} by ₹${money(over)} (outstanding ₹${money(outstanding)}).',
      'கடன் வரம்பு ₹${money(limit)} ஐ ₹${money(over)} மீறுகிறது (நிலுவை ₹${money(outstanding)}).');
  String get billLabel => _('Bill', 'பில்');
  String get giveBackLabel => _('Give back', 'திருப்பித் தர');
  String bill(double net) => _('Bill ₹${money(net)}.', 'பில் ₹${money(net)}.');
  String paid(PayMode m, double amount) => '${mode(m)} ₹${money(amount)}.';
  String giveBack(double change) => _('Give back ₹${money(change)}.', 'திருப்பித் தர வேண்டியது ₹${money(change)}.');
  String get saveOrPrint => _('Save, or save and print?', 'சேவ் பண்ணவா, அல்லது சேவ் பண்ணி பிரிண்ட் பண்ணவா?');
  String get saveTitle => _('Save the sale?', 'விற்பனையைச் சேமிக்கவா?');
  String get save => _('Save', 'சேவ்');
  String get savePrint => _('Save & Print', 'சேவ் & பிரிண்ட்');
  String get cancel => _('Cancel', 'ரத்து');
  String get no => _('No', 'வேண்டாம்');
  String get notSaved => _('Not saved. The bill is still open.', 'சேமிக்கப்படவில்லை. பில் இன்னும் திறந்துள்ளது.');
  String savedShort(String number) => _('Saved $number.', '$number சேமிக்கப்பட்டது.');
  String askAgain(bool offerPrint) => offerPrint
      ? _('Say save, or save and print.', 'சேவ், அல்லது சேவ் பண்ணி பிரிண்ட் என்று சொல்லுங்கள்.')
      : _('Say yes or no.', 'ஆமாம் அல்லது வேண்டாம் என்று சொல்லுங்கள்.');
  String hint(bool offerPrint) => offerPrint
      ? _('Say "save" or "save and print"', '"சேவ்" அல்லது "சேவ் பண்ணி பிரிண்ட்" என்று சொல்லுங்கள்')
      : _('Say "yes" or "no"', '"ஆமாம்" அல்லது "வேண்டாம்" என்று சொல்லுங்கள்');
  String get tapAnswer => _('Tap your answer', 'பதிலைத் தட்டவும்');

  // The sale done.
  String saleDone(PosResult r) => [
        _('Saved, bill ${r.number}.', 'சேமிக்கப்பட்டது, பில் ${r.number}.'),
        if (r.change > 0) giveBack(r.change),
        if (r.credit > 0) _('₹${money(r.credit)} on credit.', '₹${money(r.credit)} கடனில்.'),
        if (r.earned > 0) _('${quantity(r.earned)} points earned.', '${quantity(r.earned)} புள்ளிகள் கிடைத்தன.'),
      ].join(' ');
  String saleComplete(String number) => _('Sale complete · $number', 'விற்பனை முடிந்தது · $number');
  String giveBackShown(double change) => _('Give back ₹${money(change)}', 'திருப்பித் தர ₹${money(change)}');
  String onCredit(double credit, String? customer) => _('₹${money(credit)} on credit: due from ${customer ?? 'the customer'}',
      '₹${money(credit)} கடனில்: ${customer ?? 'வாடிக்கையாளர்'} செலுத்த வேண்டியது');
  String points(double earned, double? balance) => [
        if (earned > 0) _('+${quantity(earned)} points', '+${quantity(earned)} புள்ளிகள்'),
        if (balance != null) _('balance ${quantity(balance)}', 'இருப்பு ${quantity(balance)}'),
      ].join(' · ');
  String get print => _('Print', 'பிரிண்ட்');
  String get share => _('Share PDF', 'PDF பகிர்');
  String get newSale => _('New sale', 'புதிய விற்பனை');
  String get nextOrPrint => _('Say next for a new sale, or print.', 'புதிய விற்பனைக்கு அடுத்து என்று சொல்லுங்கள், அல்லது பிரிண்ட்.');

  /// [text] as it is said: "₹1,250.50" as "1250 rupees 50 paise" (ரூபாய் / பைசா in Tamil).
  String speakable(String text) => text.replaceAllMapped(RegExp(r'₹\s?([\d,]+(?:\.\d+)?)'), (m) {
        final v = double.tryParse(m[1]!.replaceAll(',', ''));
        if (v == null) return m[0]!;
        final rupees = v.truncate(), paise = ((v - rupees) * 100).round();
        return tamil
            ? (paise == 0 ? '$rupees ரூபாய்' : '$rupees ரூபாய் $paise பைசா')
            : (paise == 0 ? '$rupees rupees' : '$rupees rupees $paise paise');
      });
}
