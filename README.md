# DoctorsModule

ASP.NET Core Web API practice task: the Doctors module.

## Endpoints

| Method | Route | Body | Success | Not found |
| --- | --- | --- | --- | --- |
| GET | api/doctors | - | 200 + list | - |
| GET | api/doctors/{id} | - | 200 + doctor | 404 |
| POST | api/doctors | CreateDoctorDto | 201 + Location | - |
| PUT | api/doctors/{id} | UpdateDoctorDto | 204 | 404 |
| DELETE | api/doctors/{id} | - | 204 | 404 |

## DTOs

- `DoctorDto`: Id, FullName, Email, Phone, Title (as text), YearsOfExperience, ClinicId, ClinicName
- `CreateDoctorDto`: FullName, Email, Phone, Title, YearsOfExperience, ClinicId
- `UpdateDoctorDto`: FullName, Email, Phone, Title, YearsOfExperience, ClinicId

## Run

```
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Swagger is available at `/swagger` in Development.
