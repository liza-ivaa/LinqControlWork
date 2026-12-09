using System;
using LinqControlWork.Variant4_Clinic;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

using var clinicStorage = new MedCenterSession();

Console.WriteLine("=== Запит 1 (терапевти) ===");
var therapists = ClinicQueries.FetchDoctorsBySpecialtyOrdered(clinicStorage, "терапевт");
foreach (var line in therapists)
{
    Console.WriteLine(line);
}