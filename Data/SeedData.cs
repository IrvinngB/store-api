namespace StoreApi.Data;

public sealed record SeedCategory(string Code, string Name, string Description);

public sealed record SeedProduct(
    string CategoryCode,
    string Name,
    string Sku,
    string Description,
    decimal Price,
    int Stock,
    bool Featured = false);

public sealed record SeedUser(
    string Name,
    string Email,
    string Role,
    string Phone,
    string Address,
    string City,
    decimal Lat,
    decimal Lng);

public static class SeedData
{
    public static readonly IReadOnlyList<SeedCategory> Categories =
    [
        new("ALM", "Almacén Natural", "Harinas integrales, legumbres, cereales, pastas artesanales y conservas sin aditivos."),
        new("INF", "Infusiones y Café", "Tés en hebras, yerba mate orgánica, café de especialidad y mezclas botánicas."),
        new("FRU", "Frutos Secos y Semillas", "Almendras, nueces, castañas, semillas activadas y mixes energéticos a granel."),
        new("ACE", "Aceites y Condimentos", "Aceites prensados en frío, vinagres vivos, sales minerales y especias puras."),
        new("CUI", "Cuidado Personal", "Cosmética natural, jabones vegetales, champús sólidos y aceites esenciales."),
        new("SUP", "Suplementos y Botánicos", "Adaptógenos, proteínas vegetales, superalimentos en polvo y extractos herbales."),
        new("HOG", "Hogar Sustentable", "Envases reutilizables, limpieza biodegradable, bolsas de algodón y cocina sin plástico."),
        new("END", "Endulzantes y Mieles", "Miel pura de pradera, jarabes orgánicos, azúcar mascabo y cacao agroecológico.")
    ];

    public static readonly IReadOnlyList<SeedUser> Users =
    [
        new("Valentina Ríos", "valentina.admin@tienda.local", "admin", "+507 6100-1001", "Av. Balboa 420, Piso 8", "Ciudad de Panamá", 8.9740m, -79.5310m),
        new("Mateo Gómez", "mateo.manager@tienda.local", "manager", "+507 6100-1002", "Calle 50, Edificio Verde 3B", "Ciudad de Panamá", 8.9850m, -79.5190m),
        new("Lucía Fernández", "lucia.manager@tienda.local", "manager", "+507 6100-1003", "Vía Argentina 118", "Ciudad de Panamá", 8.9910m, -79.5230m),
        new("Santiago Herrera", "santiago.soporte@tienda.local", "support", "+507 6100-1004", "San Francisco, Calle 71", "Ciudad de Panamá", 8.9935m, -79.5030m),
        new("Camila Mendoza", "camila.soporte@tienda.local", "support", "+507 6100-1005", "Costa del Este, Paseo del Mar", "Ciudad de Panamá", 9.0105m, -79.4680m),
        new("Carlos Mendoza", "carlos.repartidor@tienda.local", "driver", "+507 6150-3001", "Base Logística Vía España", "Ciudad de Panamá", 8.9920m, -79.5180m),
        new("Valeria Quintero", "valeria.repartidora@tienda.local", "driver", "+507 6150-3002", "Hub Reparto San Francisco", "Ciudad de Panamá", 8.9945m, -79.5050m),
        new("Sofía Martínez", "cliente@tienda.local", "customer", "+507 6200-2001", "El Cangrejo, Calle Alberto Navarro 14", "Ciudad de Panamá", 8.9924m, -79.5248m),
        new("Martín López", "martin.lopez@correo.local", "customer", "+507 6200-2002", "Clayton, Residencial del Bosque 22", "Ciudad de Panamá", 9.0012m, -79.5785m),
        new("Elena Castro", "elena.castro@correo.local", "customer", "+507 6200-2003", "Obarrio, Calle 58 Este", "Ciudad de Panamá", 8.9862m, -79.5174m),
        new("Diego Vargas", "diego.vargas@correo.local", "customer", "+507 6200-2004", "Bella Vista, Calle 45", "Ciudad de Panamá", 8.9781m, -79.5284m),
        new("Paula Silva", "paula.silva@correo.local", "customer", "+507 6200-2005", "Altos de Panamá, Calle del Prado 9", "Ciudad de Panamá", 9.0294m, -79.5321m),
        new("Lucas Morales", "lucas.morales@correo.local", "customer", "+507 6200-2006", "Boquete Centro, Av. Principal", "Boquete", 8.7802m, -82.4325m),
        new("Julieta Navarro", "julieta.navarro@correo.local", "customer", "+507 6200-2007", "Casco Antiguo, Calle 4ta", "Ciudad de Panamá", 8.9525m, -79.5350m),
        new("Andrés Romero", "andres.romero@correo.local", "customer", "+507 6200-2008", "Brisas del Golf, Calle 12", "Ciudad de Panamá", 9.0510m, -79.4520m),
        new("Carolina Ortiz", "carolina.ortiz@correo.local", "customer", "+507 6200-2009", "Coronado, Paseo Las Palmas 5", "Coronado", 8.5450m, -79.9080m),
        new("Nicolás Duarte", "nicolas.duarte@correo.local", "customer", "+507 6200-2010", "David, Barrio Bolívar Calle 3", "David", 8.4273m, -82.4308m)
    ];

    public static readonly IReadOnlyList<SeedProduct> Products =
    [
        // 1. Almacén Natural (16 products)
        new("ALM", "Avena Arrollada Orgánica 500g", "ALM-001", "Hojuelas gruesas de avena integral cultivada sin agroquímicos, ideal para porridge y granola.", 4.50m, 48, true),
        new("ALM", "Quinoa Real Blanca Lavada 500g", "ALM-002", "Grano andino de alto valor proteico, libre de saponinas y listo para hervir.", 6.80m, 35, true),
        new("ALM", "Quinoa Roja Orgánica 400g", "ALM-003", "Variedad de grano firme y sabor intenso a nuez, perfecta para ensaladas tibias.", 7.20m, 22),
        new("ALM", "Arroz Integral Yamaní 1kg", "ALM-004", "Arroz de grano corto y textura suave, conservando su salvado natural y minerales.", 5.40m, 40),
        new("ALM", "Arroz Basmati Integral 500g", "ALM-005", "Aromático y liviano, de cultivo sustentable y bajo índice glucémico.", 5.90m, 28),
        new("ALM", "Lentejas Pardinas Agroecológicas 500g", "ALM-006", "Lentejas pequeñas de cocción rápida que no requieren remojo prolongado.", 4.20m, 55),
        new("ALM", "Lentejón Turco Coral 500g", "ALM-007", "Lenteja roja pelada ideal para sopas cremosas, curries y dhal en 15 minutos.", 4.90m, 30),
        new("ALM", "Garbanzos Seleccionados 500g", "ALM-008", "Garbanzos calibre grande de piel fina, excelentes para hummus casero y guisos.", 3.95m, 60),
        new("ALM", "Porotos Negros Orgánicos 500g", "ALM-009", "Cosecha agroecológica rica en fibra, hierro y antioxidantes naturales.", 4.10m, 42),
        new("ALM", "Porotos Aduki 500g", "ALM-010", "Pequeña legumbre oriental de sabor ligeramente dulce y fácil digestión.", 5.20m, 18),
        new("ALM", "Harina Integral de Trigo Molienda a Piedra 1kg", "ALM-011", "Molienda lenta que conserva el germen de trigo y todo su aroma para panificación con masa madre.", 3.80m, 45),
        new("ALM", "Harina de Almendras Sin Piel 250g", "ALM-012", "Almendras blanqueadas finamente molidas para repostería sin gluten y keto.", 8.90m, 20),
        new("ALM", "Harina de Coco Orgánica 400g", "ALM-013", "Rica en fibra y de aroma suave, obtenida de pulpa de coco secada a baja temperatura.", 6.40m, 26),
        new("ALM", "Harina de Trigo Sarraceno 500g", "ALM-014", "Pseudocereal naturalmente libre de gluten, ideal para crepes, panes y panqueques.", 5.75m, 32),
        new("ALM", "Fideos Fusilli de Arroz Integral y Quinoa 400g", "ALM-015", "Pasta artesanal sin gluten secada a baja temperatura que mantiene su firmeza al dente.", 4.85m, 38),
        new("ALM", "Tomates Triturados en Botella de Vidrio 680g", "ALM-016", "Solo tomates madurados al sol y una pizca de sal marina, sin conservantes ni ácido cítrico.", 5.10m, 24),

        // 2. Infusiones y Café (16 products)
        new("INF", "Café de Especialidad Boquete Tueste Medio 250g", "INF-001", "Granos 100% Arábica de altura con notas a cacao, panela y cítricos dulces.", 14.50m, 30, true),
        new("INF", "Café Orgánico de Sombra Molido 250g", "INF-002", "Cultivado bajo bosque nativo, molienda media ideal para prensa francesa y filtro.", 13.20m, 25),
        new("INF", "Café en Grano Geisha Reserva 200g", "INF-003", "Micro-lote floral con perfil a jazmín, bergamota y durazno blanco.", 26.00m, 9, true),
        new("INF", "Té Verde Sencha en Hebras 80g", "INF-004", "Hojas enteras vaporizadas con notas frescas y herbales, rico en catequinas.", 8.40m, 28),
        new("INF", "Té Matcha Ceremonial Orgánico 50g", "INF-005", "Polvo fino de primera cosecha cultivado a la sombra, color verde vibrante y sabor umami.", 19.80m, 14, true),
        new("INF", "Té Negro Earl Grey con Bergamota Natural 80g", "INF-006", "Hebras de té negro Assam perfumadas con aceite esencial puro de bergamota italiana.", 8.60m, 22),
        new("INF", "Té Oolong Azul de Montaña 75g", "INF-007", "Oxidación media con notas tostadas y florales, permite múltiples infusiones.", 10.50m, 16),
        new("INF", "Infusión Manzanilla Flores Enteras 60g", "INF-008", "Capullos florales secados a la sombra, suaves y digestivos para antes de dormir.", 5.20m, 36),
        new("INF", "Blend Digestivo Menta, Cedrón y Jengibre 70g", "INF-009", "Mezcla refrescante de hierbas agroecológicas cosechadas a mano.", 6.90m, 31),
        new("INF", "Rooibos Sudáfrica con Vainilla y Canela 80g", "INF-010", "Infusión naturalmente libre de cafeína, dulce y reconfortante para cualquier hora.", 8.90m, 20),
        new("INF", "Chai Masala Especiado en Hebras 90g", "INF-011", "Té negro con cardamomo verde, canela Ceilán, clavo de olor, jengibre y pimienta.", 9.40m, 27),
        new("INF", "Yerba Mate Orgánica Estacionamiento Natural 500g", "INF-012", "Secado sin humo y estacionada 18 meses en bolsas de arpillera, sabor suave y duradero.", 7.50m, 40),
        new("INF", "Yerba Mate con Hierbas Serranas 500g", "INF-013", "Combinación equilibrada con peperina, poleo y cedrón de cultivo limpio.", 7.80m, 33),
        new("INF", "Hibisco Flores Secas (Jamaica) 100g", "INF-014", "Infusión rubí rica en vitamina C, deliciosa fría o caliente.", 5.60m, 44),
        new("INF", "Té Blanco Pai Mu Tan 60g", "INF-015", "Brotes jóvenes de mínima oxidación, delicado y antioxidante.", 11.90m, 12),
        new("INF", "Cacao Cascarilla Tostada para Infusión 200g", "INF-016", "Cascarilla de cacao agroecológico de aroma profundo a chocolate y cero calorías.", 6.20m, 29),

        // 3. Frutos Secos y Semillas (16 products)
        new("FRU", "Almendras Nonpareil Naturales 250g", "FRU-001", "Almendras enteras crudas sin sal, crujientes y ricas en vitamina E.", 7.90m, 50, true),
        new("FRU", "Nueces Mariposa Extra Light 250g", "FRU-002", "Mitades enteras de cosecha reciente, fuente natural de Omega-3.", 8.50m, 42),
        new("FRU", "Castañas de Cajú Tostadas sin Sal 250g", "FRU-003", "Tostado suave al horno sin aceites agregados, textura cremosa.", 9.20m, 36, true),
        new("FRU", "Avellanas Peladas Tostadas 200g", "FRU-004", "Ideales para snacks, granolas o preparar pasta de avellanas casera.", 9.80m, 19),
        new("FRU", "Pistachos Tostados con Sal Marina 200g", "FRU-005", "Pistachos abiertos naturalmente con un toque sutil de sal marina.", 11.40m, 24),
        new("FRU", "Nueces Pecán Peladas 200g", "FRU-006", "Mitades seleccionadas de sabor mantecoso y dulce natural.", 10.60m, 17),
        new("FRU", "Mix Energético Sendero 300g", "FRU-007", "Almendras, nueces, cajú, semillas de zapallo, arándanos rojos y pasas rubias.", 8.40m, 46),
        new("FRU", "Semillas de Chía Orgánicas 250g", "FRU-008", "Limpias y de alta pureza, excelentes para puddings, licuados y panes.", 4.60m, 65),
        new("FRU", "Semillas de Lino Dorado 400g", "FRU-009", "Sabor suave y alto aporte de lignanos y fibra soluble.", 3.90m, 52),
        new("FRU", "Semillas de Zapallo Peladas Crudas 250g", "FRU-010", "Pepitas verdes ricas en zinc, magnesio y proteína vegetal.", 6.70m, 38),
        new("FRU", "Semillas de Girasol Peladas 400g", "FRU-011", "Ideales para tostar y sumar a ensaladas, panes integrales o granolas.", 3.60m, 60),
        new("FRU", "Semillas de Sésamo Integral 250g", "FRU-012", "Sésamo sin descascarar con alto contenido de calcio biodisponible.", 4.10m, 44),
        new("FRU", "Arándanos Rojos Deshidratados sin Azúcar 200g", "FRU-013", "Endulzados únicamente con jugo concentrado de manzana orgánica.", 6.90m, 27),
        new("FRU", "Dátiles Medjool Naturales 250g", "FRU-014", "Tiernos y carnosos, sin jarabe de glucosa ni conservantes.", 8.80m, 31),
        new("FRU", "Mantequilla de Maní 100% Natural 380g", "FRU-015", "Solo maní tostado molido a piedra, sin aceite hidrogenado ni azúcar.", 6.50m, 45),
        new("FRU", "Pasta de Almendras Pura 250g", "FRU-016", "Cremosa y nutritiva, elaborada exclusivamente con almendras tostadas.", 11.90m, 15),

        // 4. Aceites y Condimentos (16 products)
        new("ACE", "Aceite de Oliva Virgen Extra Primera Prensada 500ml", "ACE-001", "Acidez menor a 0.3%, extracción en frío de aceitunas arbequinas y botella oscura.", 14.90m, 34, true),
        new("ACE", "Aceite de Coco Virgen Orgánico Prensado en Frío 360ml", "ACE-002", "Aroma y sabor natural a coco fresco, apto tanto para cocina como cuidado corporal.", 11.20m, 29),
        new("ACE", "Aceite de Sésamo Tostado Artesanal 250ml", "ACE-003", "Intenso y aromático para terminar salteados, woks y aderezos orientales.", 9.80m, 21),
        new("ACE", "Aceite de Palta Prensado en Frío 250ml", "ACE-004", "Alto punto de humo y perfil suave, rico en grasas monoinsaturadas.", 13.50m, 16),
        new("ACE", "Vinagre de Manzana Orgánico con la Madre 500ml", "ACE-005", "Sin filtrar ni pasteurizar, fermentación natural con cultivo vivo.", 7.40m, 38, true),
        new("ACE", "Aceto Balsámico Tradicional en Vidrio 250ml", "ACE-006", "Mosto de uva concentrado y madurado en madera, sin caramelo artificial.", 8.90m, 25),
        new("ACE", "Sal Marina en Escamas Cosecha Manual 250g", "ACE-007", "Cristales crujientes secados al sol y al viento, sin antiaglutinantes.", 5.80m, 40),
        new("ACE", "Sal Rosada del Himalaya Fina 500g", "ACE-008", "Sal mineral pura de roca, molienda fina para uso diario.", 4.70m, 55),
        new("ACE", "Cúrcuma en Polvo Agroecológica 100g", "ACE-009", "Raíz molida de alto tenor de curcumina y color dorado intenso.", 4.50m, 48),
        new("ACE", "Pimienta Negra en Grano Tellicherry 80g", "ACE-010", "Bayas grandes seleccionadas de aroma punzante y fresco para molinillo.", 5.40m, 33),
        new("ACE", "Canela de Ceilán en Rama 50g", "ACE-011", "Canela verdadera de corteza fina, dulce y delicada.", 6.60m, 26),
        new("ACE", "Pimentón Dulce Ahumado Natural 100g", "ACE-012", "Secado lento con leña de roble, sin colorantes ni agregados.", 4.90m, 37),
        new("ACE", "Ghee Manteca Clarificada de Pastura 300g", "ACE-013", "Libre de lactosa y caseína, elaborada a fuego lento con leche de vacas de pastoreo.", 12.40m, 22),
        new("ACE", "Tahini Pasta de Sésamo Artesanal 280g", "ACE-014", "Semillas de sésamo levemente tostadas y molidas hasta lograr una textura sedosa.", 8.20m, 28),
        new("ACE", "Salsa de Soja Fermentación Natural Sin TACC 250ml", "ACE-015", "Tamari fermentado durante 12 meses sin trigo ni glutamato monosódico.", 7.90m, 20),
        new("ACE", "Levadura Nutricional en Copos 150g", "ACE-016", "Sabor natural similar al queso, fuente de vitaminas del complejo B y proteína.", 6.80m, 35),

        // 5. Cuidado Personal (15 products)
        new("CUI", "Champú Sólido Romero y Ortiga 90g", "CUI-001", "Fórmula fortificante sin sulfatos ni siliconas, rinde hasta 70 lavados y cero plástico.", 9.50m, 40, true),
        new("CUI", "Acondicionador Sólido Karité y Argán 75g", "CUI-002", "Nutrición profunda que desenreda y aporta brillo sin dejar residuo pesado.", 9.90m, 32),
        new("CUI", "Jabón Vegetal de Caléndula y Avena 110g", "CUI-003", "Saponificado en frío con aceite de oliva, ideal para pieles sensibles.", 5.40m, 50),
        new("CUI", "Jabón Detox de Carbón Activado y Tea Tree 110g", "CUI-004", "Limpieza profunda para rostro y cuerpo con aceites esenciales puros.", 5.80m, 38),
        new("CUI", "Aceite de Almendras Dulces Puro 100ml", "CUI-005", "Primera prensada en frío en frasco de vidrio ámbar para hidratación corporal y masajes.", 10.20m, 27),
        new("CUI", "Aceite Esencial de Lavanda Vera 15ml", "CUI-006", "Destilación por arrastre de vapor 100% puro, relajante y regenerador.", 12.80m, 24),
        new("CUI", "Aceite Esencial de Eucalipto Globulus 15ml", "CUI-007", "Aroma fresco y balsámico para difusores, vaporizaciones y bienestar respiratorio.", 10.90m, 30),
        new("CUI", "Desodorante Natural en Crema Lavanda y Coco 60g", "CUI-008", "Sin aluminio ni alcohol, protege con óxido de zinc, manteca de karité y almidón.", 8.60m, 34),
        new("CUI", "Bálsamo Labial Cera Candelilla y Cacao 15g", "CUI-009", "Vegano, en lata reutilizable, repara labios resecos con manteca de cacao orgánica.", 4.90m, 60),
        new("CUI", "Agua de Rosas Tónico Facial Hidrolato 125ml", "CUI-010", "Destilado puro de pétalos de rosa damascena, calma y equilibra el pH de la piel.", 11.50m, 22),
        new("CUI", "Sérum Facial Rosa Mosqueta y Jojoba 30ml", "CUI-011", "Regeneración nocturna con vitamina E natural y aceites orgánicos livianos.", 18.40m, 16, true),
        new("CUI", "Pasta Dental Natural Menta y Arcilla Blanca 90g", "CUI-012", "Sin flúor ni espumantes sintéticos, en frasco de vidrio retornable.", 7.90m, 29),
        new("CUI", "Cepillo de Dientes de Bambú Cerdas Suaves", "CUI-013", "Mango 100% biodegradable de bambú moso tratado con cera vegetal.", 3.50m, 75),
        new("CUI", "Crema Corporal Hidratante Karité y Vainilla 200g", "CUI-014", "Emulsión botánica de rápida absorción sin parabenos ni derivados del petróleo.", 14.20m, 21),
        new("CUI", "Sal de Baño Relajante Epsom y Lavanda 400g", "CUI-015", "Sulfato de magnesio con flores secas de lavanda para aliviar tensiones musculares.", 9.10m, 25),

        // 6. Suplementos y Botánicos (15 products)
        new("SUP", "Espirulina Orgánica en Polvo 150g", "SUP-001", "Microalga secada a baja temperatura rica en clorofila, hierro y aminoácidos esenciales.", 13.90m, 26),
        new("SUP", "Maca Peruana Gelatinizada Orgánica 200g", "SUP-002", "Raíz andina pre-cocida para mejor digestión, aporta vitalidad y resistencia natural.", 11.80m, 33, true),
        new("SUP", "Proteína Vegetal de Arveja y Arroz 500g", "SUP-003", "Perfil completo de aminoácidos sin edulcorantes artificiales ni saborizantes químicos.", 22.50m, 18),
        new("SUP", "Ashwagandha Raíz en Polvo Orgánica 120g", "SUP-004", "Adaptógeno tradicional ayurvédico para el manejo del estrés y descanso reparador.", 16.40m, 20),
        new("SUP", "Melena de León Extracto en Polvo 100g", "SUP-005", "Hongo funcional de cuerpo fructífero para enfoque, memoria y claridad mental.", 24.90m, 11, true),
        new("SUP", "Reishi Orgánico en Polvo 100g", "SUP-006", "Hongo adaptógeno de soporte inmunológico y equilibrio diario.", 23.50m, 14),
        new("SUP", "Magnesio Citrato Puro en Polvo 200g", "SUP-007", "Alta biodisponibilidad sin excipientes ni rellenos, para descanso y función muscular.", 15.80m, 35),
        new("SUP", "Psyllium Husk Fibra Soluble 200g", "SUP-008", "Cáscara de psyllium molida para salud digestiva y panificación sin gluten.", 9.90m, 28),
        new("SUP", "Clorofila Líquida con Menta Natural 250ml", "SUP-009", "Extracto concentrado en botella de vidrio para diluir en agua fresca.", 14.60m, 22),
        new("SUP", "Cacao Alcalino Puro sin Azúcar 250g", "SUP-010", "Rico en teobromina, magnesio y polifenoles antioxidantes.", 8.90m, 40),
        new("SUP", "Polen de Abejas Multifloral Granulado 180g", "SUP-011", "Recolectado en colmenas libres de pesticidas, secado suave al sol.", 12.20m, 19),
        new("SUP", "Propóleo Extracto Puro con Gotero 30ml", "SUP-012", "Defensa natural para garganta y vías respiratorias de apicultura responsable.", 10.40m, 31),
        new("SUP", "Açaí Liofilizado Orgánico en Polvo 100g", "SUP-013", "Fruto amazónico secado en frío que conserva todos sus antocianos para bowls y smoothies.", 18.90m, 15),
        new("SUP", "Jengibre Orgánico en Polvo 100g", "SUP-014", "Aromático y concentrado para infusiones, shots matutinos y cocina.", 5.50m, 42),
        new("SUP", "Hierba de Trigo (Wheatgrass) Orgánica 120g", "SUP-015", "Brotes jóvenes deshidratados ricos en enzimas y micronutrientes verdes.", 13.40m, 17),

        // 7. Hogar Sustentable (14 products)
        new("HOG", "Set x3 Envoltorios de Cera de Abeja Reutilizables", "HOG-001", "Tela de algodón orgánico con cera de abeja, resina de pino y jojoba para reemplazar el film plástico.", 13.50m, 32, true),
        new("HOG", "Bolsa de Compras Red de Algodón Orgánico", "HOG-002", "Resistente, lavable y compacta, soporta hasta 10 kg de frutas y verduras.", 6.90m, 55),
        new("HOG", "Pack x4 Bolsitas de Lienzo para Granel", "HOG-003", "Con cordón de algodón y etiqueta con tara impresa para comprar semillas y legumbres sin envases.", 8.80m, 44),
        new("HOG", "Frasco Hermético de Vidrio Borosilicato con Tapa Bambú 1L", "HOG-004", "Ideal para conservar harinas, frutos secos y café manteniendo la frescura.", 9.40m, 38),
        new("HOG", "Cepillo Lavaplatos de Madera y Fibra de Tampico", "HOG-005", "Cerdas vegetales resistentes al calor y cabezal compostable.", 6.50m, 40),
        new("HOG", "Esponja Vegetal Luffa Natural Pack x2", "HOG-006", "Cultivada sin blanqueadores para cocina o baño, 100% compostable al final de su vida útil.", 4.80m, 62),
        new("HOG", "Jabón Sólido Lavaplatos Cítrico Biodegradable 180g", "HOG-007", "Desengrasa con aceite esencial de limón y coco, reemplaza dos botellas plásticas.", 6.90m, 36),
        new("HOG", "Detergente Ecológico para Ropa Lavanda 1.5L", "HOG-008", "Tensioactivos vegetales hipoalergénicos aptos para aguas grises y riego.", 12.90m, 25),
        new("HOG", "Botella Térmica de Acero Inoxidable 750ml", "HOG-009", "Doble pared al vacío que mantiene frío 24 h y calor 12 h, libre de BPA.", 21.00m, 20, true),
        new("HOG", "Infusor de Té en Hebras de Acero Inoxidable", "HOG-010", "Malla microperforada con tapa para taza o tetera, sin residuos y fácil de limpiar.", 7.20m, 45),
        new("HOG", "Vela de Cera de Soja en Frasco Ámbar Eucalipto y Pino", "HOG-011", "Pabilo de algodón y aceites esenciales puros, combustión limpia sin parafina.", 14.50m, 23),
        new("HOG", "Set x4 Sorbetes de Acero Inoxidable + Cepillo Limpiador", "HOG-012", "Incluye funda de lienzo para llevar a todos lados.", 6.40m, 48),
        new("HOG", "Jabón Blanco de Coco para Ropa Delicada 150g", "HOG-013", "Elaborado artesanalmente sin blanqueadores ópticos ni perfumes sintéticos.", 4.60m, 50),
        new("HOG", "Tabla de Corte de Bambú Orgánico 35x25cm", "HOG-014", "Superficie antibacteriana natural curada con aceite vegetal comestible.", 16.80m, 18),

        // 8. Endulzantes y Mieles (14 products)
        new("END", "Miel Pura de Pradera Sin Pasteurizar 500g", "END-001", "Cosecha cruda de apicultores locales que conserva todas sus enzimas y polen natural.", 9.60m, 42, true),
        new("END", "Miel Cremosa de Monte Nativo 450g", "END-002", "Cristalización fina natural de textura untable y notas florales silvestres.", 10.40m, 29),
        new("END", "Azúcar Mascabo Integral Agroecológica 500g", "END-003", "Jugo de caña evaporado y molido sin refinar, rico en melaza y minerales.", 4.40m, 58),
        new("END", "Panela Orgánica Granulada 500g", "END-004", "Endulzante integral de caña con notas a caramelo, ideal para café y repostería.", 4.70m, 46),
        new("END", "Azúcar de Flores de Coco Orgánica 350g", "END-005", "Bajo índice glucémico y delicioso sabor tostado a caramelo suave.", 7.90m, 31),
        new("END", "Jarabe de Arce Puro Grado A (Maple) 250ml", "END-006", "100% savia de arce concentrada en botella de vidrio, sin jarabe de maíz.", 14.80m, 19),
        new("END", "Sirope de Agave Azul Orgánico 350g", "END-007", "Endulzante líquido de disolución inmediata en bebidas frías o calientes.", 8.90m, 27),
        new("END", "Stevia en Hojas Secas Naturales 50g", "END-008", "Hojas enteras para endulzar mate, té e infusiones de forma 100% natural.", 4.90m, 40),
        new("END", "Extracto Líquido de Stevia Pura Sin Alcohol 60ml", "END-009", "Sin maltodextrina ni sucralosa, solo glucósidos de esteviol en agua purificada.", 7.60m, 34),
        new("END", "Nibs de Cacao Crudo Orgánico 200g", "END-010", "Trozos de grano de cacao fermentado y secado al sol, crujientes e intensos.", 8.50m, 30),
        new("END", "Chocolate Amargo 80% Cacao Orgánico 90g", "END-011", "Tableta bean-to-bar endulzada con azúcar de coco, solo 3 ingredientes.", 6.80m, 37, true),
        new("END", "Chocolate 70% con Almendras y Sal Marina 90g", "END-012", "Contraste perfecto entre cacao fino de aroma, almendras tostadas y escamas de sal.", 7.10m, 28),
        new("END", "Dulce de Arándanos Orgánicos Endulzado con Mosto 300g", "END-013", "Fruta entera cocida lentamente sin azúcar refinada ni pectina sintética.", 6.90m, 24),
        new("END", "Mermelada de Frutilla y Chía sin Azúcar Agregada 300g", "END-014", "Elaborada con 80% fruta agroecológica, jugo de manzana y semillas de chía.", 6.90m, 26)
    ];

    public static readonly IReadOnlyList<(string ProductSku, string UserEmail, int Rating, string Comment)> Reviews =
    [
        ("ALM-001", "cliente@tienda.local", 5, "La mejor avena que probé, hojuelas enteras y súper limpias. Rinde muchísimo para el desayuno."),
        ("ALM-001", "martin.lopez@correo.local", 5, "Excelente calidad, se nota la diferencia con la industrial apenas la abrís."),
        ("ALM-002", "elena.castro@correo.local", 5, "Viene perfectamente lavada, no queda nada amarga y los granos quedan bien sueltos."),
        ("INF-001", "diego.vargas@correo.local", 5, "Un aroma increíble apenas abrís la bolsa. En prensa francesa queda espectacular."),
        ("INF-001", "cliente@tienda.local", 5, "Tueste súper equilibrado, nada quemado y con notas a cacao bien marcadas."),
        ("INF-003", "lucas.morales@correo.local", 5, "Vale cada centavo. Un Geisha floral y limpio para disfrutar los fines de semana."),
        ("INF-005", "paula.silva@correo.local", 5, "Color verde brillante de verdad, espuma perfecto y no tiene gusto amargo."),
        ("FRU-001", "julieta.navarro@correo.local", 5, "Súper frescas y crujientes, ni una almendra rancia. Ya volví a pedir."),
        ("FRU-003", "andres.romero@correo.local", 4, "Muy ricas las castañas de cajú, punto justo de tostado sin nada de aceite."),
        ("ACE-001", "carolina.ortiz@correo.local", 5, "Aceite de oliva de verdad, frutado y con ese picor suave al final que demuestra que es fresco."),
        ("ACE-005", "nicolas.duarte@correo.local", 5, "Se ve la madre en el fondo de la botella, excelente vinagre vivo."),
        ("CUI-001", "cliente@tienda.local", 5, "Hace muchísima espuma, deja el pelo limpio por más días y dura más de dos meses."),
        ("CUI-011", "elena.castro@correo.local", 5, "Liviano, se absorbe rápido y deja la piel luminosa a la mañana."),
        ("SUP-002", "martin.lopez@correo.local", 5, "Al ser gelatinizada cae súper liviana al estómago. Ideal con licuado a la mañana."),
        ("SUP-005", "diego.vargas@correo.local", 5, "Lo tomo con el café de la mañana hace tres semanas, excelente calidad de extracto."),
        ("HOG-001", "paula.silva@correo.local", 5, "No usé más film plástico desde que compré este pack. Sellan bárbaro con el calor de las manos."),
        ("HOG-009", "lucas.morales@correo.local", 5, "Mantiene el agua fresca todo el día incluso en la mochila bajo el sol."),
        ("END-001", "julieta.navarro@correo.local", 5, "Miel pura de verdad, con aroma floral y textura increíble."),
        ("END-011", "carolina.ortiz@correo.local", 5, "Chocolate intenso, sin exceso de dulce y con ingredientes limpios.")
    ];
}
