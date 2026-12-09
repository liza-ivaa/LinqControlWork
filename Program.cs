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

Console.WriteLine("\n=== Запит 2 (пацієнти після 1996) ===");
var patientsDict = ClinicQueries.FetchPatientsBornAfterYearAsDict(clinicStorage, 1996);
foreach (var pair in patientsDict)
{
    Console.WriteLine($"{pair.Key}: {pair.Value} візитів");
}

Console.WriteLine("\n=== Запит 3 (статистика вартості по лікарях) ===");
var doctorCosts = ClinicQueries.FetchDoctorCostStatistics(clinicStorage);
foreach (var line in doctorCosts)
{
    Console.WriteLine(line);
}
Console.WriteLine("\n=== Запит 4 (усі лікарі та пацієнти за алфавітом) ===");
var allPeople = ClinicQueries.FetchAllPeopleSortedAlphabetically(clinicStorage);
foreach (var person in allPeople)
{
    Console.WriteLine(person);
}

Console.WriteLine("\n=== Запит 5 (перший і останній візит кожного пацієнта) ===");
var visitRanges = ClinicQueries.FetchPatientFirstAndLastVisitDates(clinicStorage);
foreach (var line in visitRanges)
{
    Console.WriteLine(line);
}

Console.WriteLine("\n=== Запит 6 (прибутковість по місяцях) ===");
var monthlyRevenue = ClinicQueries.FetchMonthlyAppointmentRevenue(clinicStorage);
foreach (var line in monthlyRevenue)
{
    Console.WriteLine(line);
}

Console.WriteLine("\n=== Запит 7 (були у терапевта і хірурга, але не в офтальмолога) ===");
var targetPatients = ClinicQueries.FetchPatientsWithSpecificSpecialistHistory(
    clinicStorage,
    "терапевт",
    "хірург",
    "офтальмолог");

foreach (var line in targetPatients)
{
    Console.WriteLine(line);
}

Console.WriteLine("\n=== Запит 8 (візити дорожчі за 500 грн одним рядком) ===");
string expensiveSummary = ClinicQueries.FetchExpensiveVisitsSummaryString(clinicStorage, 500m);
Console.WriteLine(expensiveSummary);
