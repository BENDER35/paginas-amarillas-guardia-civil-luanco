namespace BuscadorGuardiaCivilLuan;

/// <summary>
/// Textos de la interfaz en español, inglés, euskera y asturiano (bable).
/// Los datos (denominaciones oficiales y cargos) permanecen en castellano.
/// Misma tabla que Idioma.java: las dos versiones se comportan igual.
/// </summary>
public sealed class Idioma
{
    private readonly Dictionary<string, string> _t;
    public string Codigo { get; }
    private Idioma(string codigo, Dictionary<string, string> t) { Codigo = codigo; _t = t; }
    public string Get(string clave) => _t.TryGetValue(clave, out var v) ? v : clave;

    public static Idioma De(string? codigo) => codigo?.ToLowerInvariant() switch
    {
        "en" or "english" => new Idioma("en", En),
        "eu" or "euskera" or "basque" => new Idioma("eu", Eu),
        "ast" or "bable" or "asturiano" or "asturian" => new Idioma("ast", Ast),
        _ => new Idioma("es", Es),
    };

    private static readonly Dictionary<string, string> Es = new()
    {
        ["titulo"] = "Páginas Amarillas de la Guardia Civil de Luanco",
        ["fuente"] = "Fuentes: directorio oficial de unidades de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultado 2026-12-12). Comprueba siempre el dato en la fuente antes de usarlo.",
        ["resultados"] = "resultados",
        ["sinResultados"] = "Sin resultados para esa búsqueda. Prueba con menos palabras o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribe un término (ej: luanco, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportado a",
        ["cargados"] = "contactos cargados",
        ["uso"] = """
            Uso:
              BuscadorGuardiaCivilLuan.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilLuan.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilLuan.exe --buscar <texto...> [--tipo servicio|persona]
              BuscadorGuardiaCivilLuan.exe --exportar <fichero.csv> [consulta...]
              BuscadorGuardiaCivilLuan.exe --pruebas     (pruebas automáticas)
              BuscadorGuardiaCivilLuan.exe --ayuda
            Sin argumentos arranca el modo interactivo. La búsqueda ignora
            acentos y mayúsculas: «luanco» encuentra a «Luanco» y
            «trafico» encuentra a «Tráfico».
            """,
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["titulo"] = "Yellow Pages of the Guardia Civil of Luanco",
        ["fuente"] = "Sources: the official Guardia Civil units directory (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/) and official portal (web.guardiacivil.es / sede.guardiacivil.gob.es) (checked 2026-12-12). Always verify the data at the source before use.",
        ["resultados"] = "results",
        ["sinResultados"] = "No results for that search. Try fewer words or --listar.",
        ["prompt"] = "search> ",
        ["ayudaInter"] = "Type a term (e.g. luanco, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' or 'salir'.",
        ["exportado"] = "Exported to",
        ["cargados"] = "contacts loaded",
        ["uso"] = """
            Usage:
              BuscadorGuardiaCivilLuan.exe [--idioma es|en|eu|ast] [--datos path\contactos.csv]
              BuscadorGuardiaCivilLuan.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilLuan.exe --buscar <text...> [--tipo servicio|persona]
              BuscadorGuardiaCivilLuan.exe --exportar <file.csv> [query...]
              BuscadorGuardiaCivilLuan.exe --pruebas     (automated tests)
              BuscadorGuardiaCivilLuan.exe --ayuda
            With no arguments it starts interactive mode. Search ignores
            accents and case: "luanco" finds "Luanco" and
            "trafico" finds "Tráfico".
            """,
    };

    private static readonly Dictionary<string, string> Eu = new()
    {
        ["titulo"] = "Luancoko Guardia Zibilaren Orri Horiak",
        ["fuente"] = "Iturriak: Guardia Zibilaren unitateen direktorio ofiziala (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/) eta ataria ofiziala (web.guardiacivil.es / sede.guardiacivil.gob.es) (2026-12-12ean kontsultatuta). Erabili aurretik beti egiaztatu datua iturrian.",
        ["resultados"] = "emaitza",
        ["sinResultados"] = "Ez dago emaitzarik bilaketa horretarako. Saiatu hitz gutxiagorekin edo --listar aukerarekin.",
        ["prompt"] = "bilatu> ",
        ["ayudaInter"] = "Idatzi termino bat (adib. luanco, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' edo 'salir'.",
        ["exportado"] = "Esportatua hona",
        ["cargados"] = "kontaktu kargatuak",
        ["uso"] = """
            Erabilera:
              BuscadorGuardiaCivilLuan.exe [--idioma es|en|eu|ast] [--datos bidea\contactos.csv]
              BuscadorGuardiaCivilLuan.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilLuan.exe --buscar <testua...> [--tipo servicio|persona]
              BuscadorGuardiaCivilLuan.exe --exportar <fitxategia.csv> [kontsulta...]
              BuscadorGuardiaCivilLuan.exe --pruebas     (proba automatikoak)
              BuscadorGuardiaCivilLuan.exe --ayuda
            Argumenturik gabe modu interaktiboa irekitzen da. Bilaketak
            azentuak eta maiuskulak alde batera uzten ditu: «luanco»
            hitzak «Luanco» aurkitzen du.
            """,
    };

    private static readonly Dictionary<string, string> Ast = new()
    {
        ["titulo"] = "Páxines Marielles de la Guardia Civil de Luanco",
        ["fuente"] = "Fontes: direutoriu oficial d'unidaes de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultáu'l 2026-12-12). Comprueba siempre'l datu na fonte enantes d'usalu.",
        ["resultados"] = "resultaos",
        ["sinResultados"] = "Ensin resultaos pa esa busqueda. Prueba con menos pallabres o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribi un términu (ex: luanco, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportáu a",
        ["cargados"] = "contactos cargaos",
        ["uso"] = """
            Usu:
              BuscadorGuardiaCivilLuan.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilLuan.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilLuan.exe --buscar <testu...> [--tipo servicio|persona]
              BuscadorGuardiaCivilLuan.exe --exportar <ficheru.csv> [consulta...]
              BuscadorGuardiaCivilLuan.exe --pruebas     (pruebes automátiques)
              BuscadorGuardiaCivilLuan.exe --ayuda
            Ensin argumentos arranca'l mou interactivu. La busqueda
            ignora acentos y mayuscules: «luanco» atopa a «Luanco».
            """,
    };
}
