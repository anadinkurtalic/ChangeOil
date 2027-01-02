import 'package:flutter/material.dart';
import 'package:flutter_map/flutter_map.dart';

/// OpenStreetMap tiles (free, no API key) with the attribution their usage policy requires.
List<Widget> osmLayers() => [
  TileLayer(
    urlTemplate: 'https://tile.openstreetmap.org/{z}/{x}/{y}.png',
    userAgentPackageName: 'com.changeoil.mobile',
  ),
  const RichAttributionWidget(
    alignment: AttributionAlignment.bottomLeft,
    attributions: [TextSourceAttribution('OpenStreetMap contributors')],
  ),
];
