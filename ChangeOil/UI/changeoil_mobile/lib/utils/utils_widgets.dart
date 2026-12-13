import 'dart:convert';

import 'package:flutter/material.dart';

MemoryImage imageProviderFromBase64(String base64Image) {
  return MemoryImage(base64Decode(base64Image));
}
