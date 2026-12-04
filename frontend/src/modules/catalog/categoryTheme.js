const CATEGORY_HUES = {
  'Almacén Natural': 'wheat',
  'Infusiones y Café': 'coffee',
  'Frutos Secos y Semillas': 'amber',
  'Aceites y Condimentos': 'olive',
  'Cuidado Personal': 'rose',
  'Suplementos y Botánicos': 'emerald',
  'Hogar Sustentable': 'teal',
  'Endulzantes y Mieles': 'honey',
}

export function getCategoryHue(categoryName) {
  return CATEGORY_HUES[categoryName] ?? 'wheat'
}
