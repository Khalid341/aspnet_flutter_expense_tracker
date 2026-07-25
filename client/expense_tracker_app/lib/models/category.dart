class Category {
  final int id;
  final String name;
  final String colorHex;

  const Category({
    required this.id,
    required this.name,
    required this.colorHex,
  });

  factory Category.fromJson(Map<String, dynamic> json) {
    return Category(
      id: json['id'] as int,
      name: json['name'] as String,
      colorHex: json['colorHex'] as String,
    );
  }

  Map<String, dynamic> toJson() => {
        'id': id,
        'name': name,
        'colorHex': colorHex,
      };
}
