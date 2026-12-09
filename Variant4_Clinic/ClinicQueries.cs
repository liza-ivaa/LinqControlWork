using System;
using System.Collections.Generic;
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
}