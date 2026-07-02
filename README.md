
# To Run

```
cd .\API 
dotnet run
```

# Brief description

The API is built with EntityFramework and OpenAPI with a single /patient endpoint that takes an ID number as a parameter. Patient details are stored in a simple sqlite databate in /API/Database/PatientDetails.db.

# Testing

I've created two postman requests for getting an existing patient and a patient that doesn't exist in the database. You can import the requests from the "PostmanRequests" folder.

# Improvements for Production
Include authentication (OAuth 2.0)

Compile Docker image to deploy in clean environment

Better connection string management

Encryption for patient details 
