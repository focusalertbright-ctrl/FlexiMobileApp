import 'package:flutter/material.dart';

/// The app's logo (mark, name and tagline) on a white rounded tile, for the gradient splash and sign-in screens.
class AppLogo extends StatelessWidget {
  const AppLogo({super.key, this.size = 72});

  final double size;

  @override
  Widget build(BuildContext context) => Container(
        width: size,
        height: size,
        padding: EdgeInsets.all(size * .06),
        decoration: BoxDecoration(
          color: Colors.white,
          borderRadius: BorderRadius.circular(size * .3),
          boxShadow: const [BoxShadow(color: Color(0x33000000), blurRadius: 12, offset: Offset(0, 4))],
        ),
        child: Image.asset('assets/images/app_logo.png', fit: BoxFit.contain),
      );
}
