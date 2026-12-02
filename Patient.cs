using System;

namespace CET2007_Week8_Workshop
{
    /// <summary>
    /// Represents a patient waiting for treatment in the Patient Triage System.
    /// </summary>
    public class Patient : IComparable<Patient>
    {
        /// <summary>
        /// Gets or sets the unique ID of the patient.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the patient's name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the patient's severity level, from 1 to 5.
        /// </summary>
        public int Severity { get; set; }

        /// <summary>
        /// Gets or sets whether the patient's record has been read.
        /// </summary>
        public bool IsRead { get; set; }

        /// <summary>
        /// Creates a patient using an ID, name and severity level.
        /// IsRead is initially false because the record has not yet been read.
        /// </summary>
        /// <param name="id">The patient's ID.</param>
        /// <param name="name">The patient's name.</param>
        /// <param name="severity">The patient's severity level.</param>
        public Patient(int id, string name, int severity)
        {
            Id = id;
            Name = name;
            Severity = severity;
            IsRead = false;
        }

        /// <summary>
        /// Returns a readable summary of the patient's record.
        /// </summary>
        /// <returns>The patient's ID, name and severity.</returns>
        public override string ToString()
        {
            return "ID: " + Id + ", Name: " + Name + ", Severity: " + Severity;
        }

        /// <summary>
        /// Compares this patient with another patient by name alphabetically,
        /// ignoring differences between uppercase and lowercase letters.
        /// </summary>
        /// <param name="other">The patient to compare with this patient.</param>
        /// <returns>A value indicating the alphabetical order of the two names.</returns>
        public int CompareTo(Patient other)
        {
            if (other == null)
            {
                return 1;
            }

            return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
