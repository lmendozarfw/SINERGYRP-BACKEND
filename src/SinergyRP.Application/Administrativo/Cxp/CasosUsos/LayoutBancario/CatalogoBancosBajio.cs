namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.LayoutBancario;

/// <summary>Catálogo de la hoja Captura del layout BanBajío, versión 1, 2025. La clave son los 3 primeros dígitos de la CLABE.</summary>
public static class CatalogoBancosBajio
{
    public const string ClaveBajio = "030";
    public const string EtiquetaBajio = "030-BAJIO";

    private static readonly Dictionary<string, string> PorClave = new()
    {
        ["002"] = "002-BANAMEX", ["006"] = "006-BANCOMEXT", ["009"] = "009-BANOBRAS", ["012"] = "012-BBVA BANCOMER",
        ["014"] = "014-SANTANDER", ["019"] = "019-BANJERCITO", ["021"] = "021-HSBC", ["030"] = EtiquetaBajio,
        ["036"] = "036-INBURSA", ["042"] = "042-MIFEL", ["044"] = "044-SCOTIABANK", ["058"] = "058-BANREGIO",
        ["059"] = "059-INVEX", ["060"] = "060-BANSI", ["062"] = "062-AFIRME", ["072"] = "072-BANORTE / IXE",
        ["106"] = "106-BANK OF AMERICA", ["108"] = "108-MUFG", ["110"] = "110-JP MORGAN", ["112"] = "112-BMONEX",
        ["113"] = "113-VE POR MAS", ["124"] = "124-CITI MEXICO", ["126"] = "126-CREDIT SUISSE", ["127"] = "127-AZTECA",
        ["128"] = "128-AUTOFIN", ["129"] = "129-BARCLAYS", ["130"] = "130-COMPARTAMOS", ["132"] = "132-MULTIVA BANCO",
        ["133"] = "133-ACTINVER", ["135"] = "135-NAFIN", ["136"] = "136-INTERCAM BANCO", ["137"] = "137-BANCOPPEL",
        ["138"] = "138-ABC CAPITAL", ["140"] = "140-CONSUBANCO", ["141"] = "141-VOLKSWAGEN", ["143"] = "143-CIBANCO",
        ["145"] = "145-BBASE", ["147"] = "147-BANKAOOL", ["148"] = "148-PAGATODO", ["150"] = "150-INMOBILIARIO",
        ["151"] = "151-DONDE", ["152"] = "152-BANCREA", ["154"] = "154-BANCO COVALTO", ["155"] = "155-ICBC",
        ["156"] = "156-SABADELL", ["157"] = "157-SHINHAN", ["158"] = "158-MIZUHO BANK", ["159"] = "159-BANK OF CHINA",
        ["160"] = "160-BANCO S3", ["166"] = "166-BABIEN", ["168"] = "168-HIPOTECARIA FED", ["600"] = "600-MONEXCB",
        ["601"] = "601-GBM", ["602"] = "602-MASARI", ["605"] = "605-VALUE", ["608"] = "608-VECTOR",
        ["613"] = "613-MULTIVA CBOLSA", ["616"] = "616-FINAMEX", ["617"] = "617-VALMEX", ["620"] = "620-PROFUTURO",
        ["623"] = "623-SKANDIA", ["630"] = "630-CB INTERCAM", ["631"] = "631-CI BOLSA", ["634"] = "634-FINCOMUN",
        ["636"] = "636-HDI SEGUROS", ["638"] = "638-NU MEXICO", ["646"] = "646-STP", ["648"] = "648-TACTIV CB",
        ["649"] = "649-OSKNDIA", ["652"] = "652-CREDICAPITAL", ["653"] = "653-KUSPIT", ["656"] = "656-UNAGRA",
        ["659"] = "659-ASP INTEGRA OPC", ["661"] = "661-KLAR", ["670"] = "670-LIBERTAD", ["677"] = "677-CAJA POP MEXICA",
        ["680"] = "680-CRISTOBAL COLON", ["683"] = "683-CAJA TELEFONIST", ["684"] = "684-TRANSFER", ["685"] = "685-FONDO (FIRA)",
        ["686"] = "686-INVERCAP", ["688"] = "688-CREDICLUB", ["689"] = "689-FOMPED", ["699"] = "699-FONDEADORA",
        ["703"] = "703-TESORED", ["706"] = "706-ARCUS", ["710"] = "710-NVIO", ["722"] = "722-MERCADO PAGO W",
        ["723"] = "723-CUENCA", ["728"] = "728-SPIN BY OXXO", ["732"] = "732-Peibo", ["902"] = "902-INDEVAL"
    };

    public static string? Etiqueta(string? clabe)
    {
        if (string.IsNullOrWhiteSpace(clabe) || clabe.Length < 3)
            return null;
        return PorClave.TryGetValue(clabe[..3], out var etiqueta) ? etiqueta : null;
    }
}
