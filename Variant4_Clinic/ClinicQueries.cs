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
}