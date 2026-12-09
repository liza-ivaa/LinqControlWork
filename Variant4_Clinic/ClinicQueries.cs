using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Variant4_Clinic;

public static class ClinicQueries
{
    // Запит 1: Лікарі певної спеціальності, відсортовані за кількістю пацієнтів та іменем
    public static List<string> FetchDoctorsBySpecialtyOrdered(MedCenterSession session, string targetSpecialty)
    {
        var orderedDoctors = session.Doctors
            .Where(doc => doc.MedicalSpecialty == targetSpecialty)
            .Select(doc => new
            {
                doc.DoctorName,
                UniquePatientsCount = doc.Appointments
                    .Select(visit => visit.PatientId)
                    .Distinct()
                    .Count()
            })
            .OrderByDescending(entry => entry.UniquePatientsCount)
            .ThenBy(entry => entry.DoctorName)
            .Select(entry => $"{entry.DoctorName} — {entry.UniquePatientsCount} пац.")
            .ToList();

        return orderedDoctors;
    }

// Запит 2: Пацієнти, народжені після 1996, з кількістю їхніх візитів (у форматі словника)
    public static Dictionary<string, int> FetchPatientsBornAfterYearAsDict(MedCenterSession session, short minBirthYear)
    {
        var youngPatientsVisits = session.Patients
            .Where(patient => patient.BirthYear > minBirthYear)
            .Select(patient => new
            {
                Key = $"{patient.PatientName} (ID:{patient.PatientId})",
                VisitsCount = session.Appointments.Count(visit => visit.PatientId == patient.PatientId)
            })
            .ToDictionary(item => item.Key, item => item.VisitsCount);

        return youngPatientsVisits;
    }

// Запит 3: Для кожного лікаря сума, середня, мінімальна та максимальна вартість прийомів
    public static List<string> FetchDoctorCostStatistics(MedCenterSession session, string? specialtyFilter = null)
    {
        var doctorsQuery = session.Doctors.AsQueryable();

        if (!string.IsNullOrWhiteSpace(specialtyFilter))
        {
            doctorsQuery = doctorsQuery.Where(doc => doc.MedicalSpecialty == specialtyFilter);
        }

        var statsList = doctorsQuery
            .Select(doc => new
            {
                doc.DoctorName,
                PaidCosts = session.Appointments
                    .Where(visit => visit.DoctorId == doc.DoctorId && visit.ServiceCost != null)
                    .Select(visit => visit.ServiceCost!.Value)
                    .ToList()
            })
            .ToList()
            .Select(item =>
            {
                if (item.PaidCosts.Count == 0)
                {
                    return $"{item.DoctorName}: сума = 0 грн, середня = -, мін = -, макс = -";
                }

                return $"{item.DoctorName}: сума = {item.PaidCosts.Sum():F2} грн, середня = {item.PaidCosts.Average():F2} грн, мін = {item.PaidCosts.Min():F2} грн, макс = {item.PaidCosts.Max():F2} грн";
            })
            .ToList();

        return statsList;
    }

    // Запит 4: Один алфавітний список імен усіх лікарів і пацієнтів (Прізвище -> Ім'я -> По-батькові)
    public static List<string> FetchAllPeopleSortedAlphabetically(MedCenterSession session)
    {
        var doctorNames = session.Doctors
            .Select(doc => doc.DoctorName)
            .ToList();

        var patientNames = session.Patients
            .Select(patient => patient.PatientName)
            .ToList();

        var ukComparer = StringComparer.Create(new CultureInfo("uk-UA"), ignoreCase: true);

        var mergedSortedNames = doctorNames
            .Concat(patientNames)
            .Select(fullName =>
            {
                var parts = fullName.Split(new[] { ' ', '.' }, StringSplitOptions.RemoveEmptyEntries);
                return new
                {
                    OriginalName = fullName,
                    LastName = parts.Length > 0 ? parts[0] : "",
                    FirstName = parts.Length > 1 ? parts[1] : "",
                    MiddleName = parts.Length > 2 ? parts[2] : ""
                };
            })
            .OrderBy(person => person.LastName, ukComparer)
            .ThenBy(person => person.FirstName, ukComparer)
            .ThenBy(person => person.MiddleName, ukComparer)
            .Select(person => person.OriginalName)
            .ToList();

        return mergedSortedNames;
    }

// Запит 5: Для кожного пацієнта вивести дати його першого і останнього візитів
    public static List<string> FetchPatientFirstAndLastVisitDates(MedCenterSession session)
    {
        var patientVisitsRange = session.Patients
            .Select(patient => new
            {
                patient.PatientId,
                patient.PatientName,
                VisitDates = session.Appointments
                    .Where(visit => visit.PatientId == patient.PatientId)
                    .Select(visit => visit.VisitTimestamp)
                    .ToList()
            })
            .ToList()
            .Select(item =>
            {
                if (item.VisitDates.Count == 0)
                {
                    return $"{item.PatientName} (ID:{item.PatientId}): візитів ще не було";
                }

                var firstDate = item.VisitDates.Min();
                var lastDate = item.VisitDates.Max();
                return $"{item.PatientName} (ID:{item.PatientId}): перший — {firstDate:dd.MM.yyyy HH:mm}, останній — {lastDate:dd.MM.yyyy HH:mm}";
            })
            .ToList();

        return patientVisitsRange;
    }

    // Запит 6: Для кожного місяця кількість прийомів і сумарна вартість (від найприбутковішого до найменш прибуткового)
    public static List<string> FetchMonthlyAppointmentRevenue(MedCenterSession session)
    {
        var monthlyStats = session.Appointments
            .GroupBy(visit => new
            {
                visit.VisitTimestamp.Year,
                visit.VisitTimestamp.Month
            })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                AppointmentsCount = group.Count(),
                TotalRevenue = group.Sum(visit => visit.ServiceCost ?? 0m)
            })
            .OrderByDescending(entry => entry.TotalRevenue)
            .ThenBy(entry => entry.Year)
            .ThenBy(entry => entry.Month)
            .ToList()
            .Select(entry => $"{entry.Month:D2}.{entry.Year}: {entry.AppointmentsCount} прийомів, сума = {entry.TotalRevenue:F2} грн")
            .ToList();

        return monthlyStats;
    }

    // Запит 7: Пацієнти, які були і у терапевта, і у хірурга, але не були в офтальмолога
    public static List<string> FetchPatientsWithSpecificSpecialistHistory(
        MedCenterSession session,
        string firstRequiredSpecialty,
        string secondRequiredSpecialty,
        string excludedSpecialty)
    {
        var matchingPatients = session.Patients
            .Where(patient =>
                session.Appointments.Any(visit =>
                    visit.PatientId == patient.PatientId &&
                    visit.Doctor!.MedicalSpecialty == firstRequiredSpecialty)
                &&
                session.Appointments.Any(visit =>
                    visit.PatientId == patient.PatientId &&
                    visit.Doctor!.MedicalSpecialty == secondRequiredSpecialty)
                &&
                !session.Appointments.Any(visit =>
                    visit.PatientId == patient.PatientId &&
                    visit.Doctor!.MedicalSpecialty == excludedSpecialty))
            .Select(patient => $"{patient.PatientName} (ID:{patient.PatientId}, {patient.BirthYear} р.н.)")
            .ToList();

        return matchingPatients;
    }

// Запит 8: Перелік візитів, дорожчих за P, та їх сума, зведені в один текстовий рядок через «;»
    public static string FetchExpensiveVisitsSummaryString(MedCenterSession session, decimal minPrice)
    {
        var expensiveVisits = session.Appointments
            .Where(visit => visit.ServiceCost != null && visit.ServiceCost > minPrice)
            .OrderByDescending(visit => visit.ServiceCost)
            .ThenBy(visit => visit.VisitTimestamp)
            .Select(visit => new
            {
                Description = $"Візит #{visit.AppointmentId} ({visit.VisitTimestamp:dd.MM.yyyy}: {visit.Patient!.PatientName} -> {visit.Doctor!.DoctorName}, {visit.ServiceCost:F2} грн)",
                Cost = visit.ServiceCost!.Value
            })
            .ToList();

        if (expensiveVisits.Count == 0)
        {
            return $"Візитів дорожчих за {minPrice:F2} грн не знайдено; Загальна сума: 0.00 грн";
        }

        decimal totalSum = expensiveVisits.Sum(item => item.Cost);
        var parts = expensiveVisits.Select(item => item.Description).ToList();
        parts.Add($"Загальна сума: {totalSum:F2} грн");

        return string.Join("; ", parts);
    }
}