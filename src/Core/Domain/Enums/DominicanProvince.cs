namespace EmployeeManagement.Domain.Enums;

/// <summary>
/// Demarcaciones territoriales de la República Dominicana (Distrito Nacional + 31 provincias).
/// </summary>
public enum DominicanProvince
{
    DistritoNacional = 1,
    SantoDomingo = 2,
    Azua = 3,
    Bahoruco = 4,
    Barahona = 5,
    Dajabon = 6,
    Duarte = 7,
    ElSeibo = 8,
    EliasPina = 9,
    Espaillat = 10,
    HatoMayor = 11,
    HermanasMirabal = 12,
    Independencia = 13,
    LaAltagracia = 14,
    LaRomana = 15,
    LaVega = 16,
    MariaTrinidadSanchez = 17,
    MonsenorNouel = 18,
    MonteCristi = 19,
    MontePlata = 20,
    Pedernales = 21,
    Peravia = 22,
    PuertoPlata = 23,
    Samana = 24,
    SanCristobal = 25,
    SanJoseDeOcoa = 26,
    SanJuan = 27,
    SanPedroDeMacoris = 28,
    SanchezRamirez = 29,
    Santiago = 30,
    SantiagoRodriguez = 31,
    Valverde = 32
}

public static class DominicanProvinceExtensions
{
    public static string GetDisplayName(this DominicanProvince province) => province switch
    {
        DominicanProvince.DistritoNacional => "Distrito Nacional",
        DominicanProvince.SantoDomingo => "Santo Domingo",
        DominicanProvince.Azua => "Azua",
        DominicanProvince.Bahoruco => "Bahoruco",
        DominicanProvince.Barahona => "Barahona",
        DominicanProvince.Dajabon => "Dajabón",
        DominicanProvince.Duarte => "Duarte",
        DominicanProvince.ElSeibo => "El Seibo",
        DominicanProvince.EliasPina => "Elías Piña",
        DominicanProvince.Espaillat => "Espaillat",
        DominicanProvince.HatoMayor => "Hato Mayor",
        DominicanProvince.HermanasMirabal => "Hermanas Mirabal",
        DominicanProvince.Independencia => "Independencia",
        DominicanProvince.LaAltagracia => "La Altagracia",
        DominicanProvince.LaRomana => "La Romana",
        DominicanProvince.LaVega => "La Vega",
        DominicanProvince.MariaTrinidadSanchez => "María Trinidad Sánchez",
        DominicanProvince.MonsenorNouel => "Monseñor Nouel",
        DominicanProvince.MonteCristi => "Monte Cristi",
        DominicanProvince.MontePlata => "Monte Plata",
        DominicanProvince.Pedernales => "Pedernales",
        DominicanProvince.Peravia => "Peravia",
        DominicanProvince.PuertoPlata => "Puerto Plata",
        DominicanProvince.Samana => "Samaná",
        DominicanProvince.SanCristobal => "San Cristóbal",
        DominicanProvince.SanJoseDeOcoa => "San José de Ocoa",
        DominicanProvince.SanJuan => "San Juan",
        DominicanProvince.SanPedroDeMacoris => "San Pedro de Macorís",
        DominicanProvince.SanchezRamirez => "Sánchez Ramírez",
        DominicanProvince.Santiago => "Santiago",
        DominicanProvince.SantiagoRodriguez => "Santiago Rodríguez",
        DominicanProvince.Valverde => "Valverde",
        _ => province.ToString()
    };
}
