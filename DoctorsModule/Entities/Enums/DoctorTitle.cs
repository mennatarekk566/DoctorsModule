using System.Text.Json.Serialization;

namespace DoctorsModule.Entities.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DoctorTitle
{
    Consultant,
    Specialist,
    Resident
}
