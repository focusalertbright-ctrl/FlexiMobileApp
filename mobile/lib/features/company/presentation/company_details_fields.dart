import 'package:flutter/material.dart';

import '../domain/company_details.dart';

/// The company part of a form: "Register your company" and Company details. Validated with the enclosing Form.
class CompanyDetailsInput {
  CompanyDetailsInput([CompanyDetails? initial])
      : name = TextEditingController(text: initial?.name),
        mobile = TextEditingController(text: initial?.mobile),
        address = TextEditingController(text: initial?.address),
        city = TextEditingController(text: initial?.city),
        pincode = TextEditingController(text: initial?.pincode),
        gstin = TextEditingController(text: initial?.gstin),
        email = TextEditingController(text: initial?.email),
        pan = TextEditingController(text: initial?.pan),
        state = initial == null ? null : IndianStates.codeOf(initial.state);

  final TextEditingController name, mobile, address, city, pincode, gstin, email, pan;
  String? state;

  CompanyDetails get value => CompanyDetails(
        name: name.text,
        mobile: mobile.text,
        address: address.text,
        city: city.text,
        state: state ?? '',
        pincode: pincode.text,
        gstin: gstin.text,
        email: email.text,
        pan: pan.text,
      );

  void dispose() {
    for (final c in [name, mobile, address, city, pincode, gstin, email, pan]) {
      c.dispose();
    }
  }
}

class CompanyDetailsFields extends StatefulWidget {
  const CompanyDetailsFields({super.key, required this.input, this.enabled = true, this.withEmailAndPan = false});

  final CompanyDetailsInput input;
  final bool enabled;

  /// Company details also asks the company's e-mail and PAN.
  final bool withEmailAndPan;

  @override
  State<CompanyDetailsFields> createState() => _CompanyDetailsFieldsState();
}

class _CompanyDetailsFieldsState extends State<CompanyDetailsFields> {
  static const _gap = SizedBox(height: 16);

  @override
  Widget build(BuildContext context) {
    final input = widget.input;
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        TextFormField(
          key: const Key('company-name'),
          controller: input.name,
          enabled: widget.enabled,
          decoration: const InputDecoration(labelText: 'Company name', prefixIcon: Icon(Icons.storefront_outlined)),
          textCapitalization: TextCapitalization.words,
          textInputAction: TextInputAction.next,
          validator: validateCompanyName,
        ),
        _gap,
        TextFormField(
          key: const Key('company-mobile'),
          controller: input.mobile,
          enabled: widget.enabled,
          decoration: const InputDecoration(labelText: 'Mobile', prefixIcon: Icon(Icons.phone_outlined)),
          keyboardType: TextInputType.phone,
          textInputAction: TextInputAction.next,
          autofillHints: const [AutofillHints.telephoneNumber],
          validator: validateMobile,
        ),
        if (widget.withEmailAndPan) ...[
          _gap,
          TextFormField(
            key: const Key('company-email'),
            controller: input.email,
            enabled: widget.enabled,
            decoration: const InputDecoration(labelText: 'Company e-mail', prefixIcon: Icon(Icons.alternate_email)),
            keyboardType: TextInputType.emailAddress,
            textInputAction: TextInputAction.next,
            validator: validateEmailAddress,
          ),
        ],
        _gap,
        TextFormField(
          key: const Key('company-address'),
          controller: input.address,
          enabled: widget.enabled,
          decoration: const InputDecoration(labelText: 'Address', prefixIcon: Icon(Icons.location_on_outlined)),
          textCapitalization: TextCapitalization.words,
          minLines: 1,
          maxLines: 3,
          validator: (v) => validateRequired(v, 'company address'),
        ),
        _gap,
        Row(crossAxisAlignment: CrossAxisAlignment.start, children: [
          Expanded(
            child: TextFormField(
              key: const Key('company-city'),
              controller: input.city,
              enabled: widget.enabled,
              decoration: const InputDecoration(labelText: 'City'),
              textCapitalization: TextCapitalization.words,
              textInputAction: TextInputAction.next,
              validator: (v) => validateRequired(v, 'city'),
            ),
          ),
          const SizedBox(width: 12),
          SizedBox(
            width: 130,
            child: TextFormField(
              key: const Key('company-pincode'),
              controller: input.pincode,
              enabled: widget.enabled,
              decoration: const InputDecoration(labelText: 'PIN code'),
              keyboardType: TextInputType.number,
              maxLength: 6,
              buildCounter: (_, {required currentLength, required isFocused, maxLength}) => null,
              validator: validatePincode,
            ),
          ),
        ]),
        _gap,
        DropdownButtonFormField<String>(
          key: const Key('company-state'),
          initialValue: input.state,
          isExpanded: true,
          decoration: const InputDecoration(labelText: 'State', prefixIcon: Icon(Icons.map_outlined)),
          items: [for (final (name, code) in IndianStates.all) DropdownMenuItem(value: code, child: Text(name))],
          onChanged: widget.enabled ? (v) => setState(() => input.state = v) : null,
          validator: (v) => v == null ? 'Choose the state' : null,
        ),
        _gap,
        TextFormField(
          key: const Key('company-gstin'),
          controller: input.gstin,
          enabled: widget.enabled,
          decoration: const InputDecoration(labelText: 'GSTIN (optional)', prefixIcon: Icon(Icons.receipt_outlined)),
          textCapitalization: TextCapitalization.characters,
          validator: validateGstin,
        ),
        if (widget.withEmailAndPan) ...[
          _gap,
          TextFormField(
            key: const Key('company-pan'),
            controller: input.pan,
            enabled: widget.enabled,
            decoration: const InputDecoration(labelText: 'PAN (optional)', prefixIcon: Icon(Icons.badge_outlined)),
            textCapitalization: TextCapitalization.characters,
            maxLength: 10,
            buildCounter: (_, {required currentLength, required isFocused, maxLength}) => null,
            validator: validatePan,
          ),
        ],
      ],
    );
  }
}
