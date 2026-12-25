-- Made-up sample data for an empty TN.HealthPortal database. Log in with employee code DEMO01.

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @now datetime2 = GETUTCDATE();
DECLARE @vet nvarchar(450) = 'DEMO01';

INSERT INTO Regions (Name) VALUES ('Europe');

INSERT INTO Countries (Name, RegionName) VALUES
    ('Belgium', 'Europe'),
    ('Denmark', 'Europe'),
    ('France', 'Europe'),
    ('Germany', 'Europe'),
    ('Netherlands', 'Europe');

INSERT INTO Veterinarians (EmployeeCode, Name, IsAdmin, CreatedAt, CreatedByEmployeeCode, UpdatedAt, UpdatedByEmployeeCode)
VALUES (@vet, 'Jane Example', 0, @now, @vet, @now, @vet);

INSERT INTO RegionVeterinarians (RegionsName, VeterinariansEmployeeCode) VALUES ('Europe', @vet);

INSERT INTO Farms (BlnNumber, Name, PremiseId, CountryName, Capacity, Description, History, ManuallyUpdatedAt, CreatedAt, CreatedByEmployeeCode, UpdatedAt, UpdatedByEmployeeCode)
SELECT BlnNumber, Name, PremiseId, CountryName, Capacity, Description, History, DATEADD(day, -DaysAgo, @now), @now, @vet, @now, @vet
FROM (VALUES
    ('004112', 'Willow Farm', 'NL-10482', 'Netherlands', 1250, 'Sow farm and nursery', 'New barn in 2018', 12),
    ('004127', 'Riverside Pigs', 'NL-10517', 'Netherlands', 3200, 'Finisher farm', 'One source since 2020', 34),
    ('004203', 'Oak Hill Farm', 'NL-10733', 'Netherlands', 860, 'Farrow-to-finish', 'Family farm since 1987', 402),
    ('004318', 'Meadow View', 'BE-20164', 'Belgium', 1480, 'Sow farm, weekly batches', 'New owner in 2019', 58),
    ('004355', 'Birch Lane Pigs', 'BE-20211', 'Belgium', 2400, 'Finisher farm', 'Second barn built in 2021', 91),
    ('004460', 'Stonebridge Farm', 'DE-30095', 'Germany', 1900, 'Multiplier farm', 'Restocked in 2017', 7),
    ('004471', 'Long Field Farm', 'DE-30128', 'Germany', 4100, 'Finisher farm, four barns', 'Expanded in 2016 and 2022', 447),
    ('004526', 'Sunny Acre', 'DE-30174', 'Germany', 720, 'Gilt developer unit', 'Former dairy farm', 126),
    ('004602', 'Harbour Pigs', 'DK-40036', 'Denmark', 2750, 'Sow farm, own gilts', 'Started in 2014', 23),
    ('004619', 'North Barn', 'DK-40052', 'Denmark', 1600, 'Nursery and finisher', 'Air filters since 2021', 383),
    ('004733', 'Mill Pond Farm', 'FR-50018', 'France', 980, 'Farrow-to-finish', 'Outdoor sows until 2015', 164),
    ('004758', 'Green Gate Farm', 'FR-50047', 'France', 340, 'Boar station', 'Opened in 2018', 45)
) AS Sample (BlnNumber, Name, PremiseId, CountryName, Capacity, Description, History, DaysAgo);

INSERT INTO Addresses (FarmBlnNumber, Street, StreetNumber, PostalCode, City, State)
SELECT BlnNumber, 'Example Road', '14', '0000', 'Exampletown', 'Example State'
FROM Farms;

-- Every farm gets the same details. Only Green Gate Farm (004758) has no protocols yet.
INSERT INTO ProductionTypes (FarmBlnNumber, Name)
SELECT BlnNumber, Sample.Name
FROM Farms CROSS JOIN (VALUES
    ('Sow farm'),
    ('Gilt developer'),
    ('Nursery')
) AS Sample (Name);

INSERT INTO DiseaseStatuses (FarmBlnNumber, Disease, Status, CreatedAt, CreatedByEmployeeCode, UpdatedAt, UpdatedByEmployeeCode)
SELECT BlnNumber, Disease, Status, @now, @vet, @now, @vet
FROM Farms CROSS JOIN (VALUES
    ('PRRS', 'Stable'),
    ('Swine influenza', 'Vaccinated'),
    ('Mycoplasma', 'Vaccinated'),
    ('Circovirus', 'Vaccinated'),
    ('Salmonella', 'Monitored'),
    ('Swine dysentery', 'Negative')
) AS Sample (Disease, Status);

INSERT INTO Sources (FarmBlnNumber, Category, Description)
SELECT BlnNumber, Category, Sample.Description
FROM Farms CROSS JOIN (VALUES
    ('Gilts', 'Two new groups a year'),
    ('Semen', 'Weekly delivery')
) AS Sample (Category, Description);

INSERT INTO Manufacturers (Name) VALUES
    ('Demo Vet Supplies'),
    ('Example Biologics'),
    ('Sample Animal Health');

INSERT INTO Products (Name, ManufacturerName, IsApproved, CreatedAt, CreatedByEmployeeCode, UpdatedAt, UpdatedByEmployeeCode)
SELECT Name, ManufacturerName, 1, @now, @vet, @now, @vet
FROM (VALUES
    ('Circovirus vaccine', 'Demo Vet Supplies'),
    ('E. coli vaccine', 'Sample Animal Health'),
    ('Erysipelas vaccine', 'Sample Animal Health'),
    ('Mycoplasma vaccine', 'Demo Vet Supplies'),
    ('Parvovirus vaccine', 'Sample Animal Health'),
    ('PRRS vaccine', 'Example Biologics'),
    ('Swine influenza vaccine', 'Example Biologics'),
    ('Worm treatment, injection', 'Example Biologics'),
    ('Worm treatment, powder', 'Demo Vet Supplies')
) AS Sample (Name, ManufacturerName);

INSERT INTO Pathogens (Name, CreatedAt, CreatedByEmployeeCode, UpdatedAt, UpdatedByEmployeeCode)
SELECT Name, @now, @vet, @now, @vet
FROM (VALUES
    ('Erysipelas'),
    ('Escherichia coli'),
    ('Mycoplasma'),
    ('Porcine circovirus'),
    ('Porcine parvovirus'),
    ('PRRS virus'),
    ('Swine influenza virus')
) AS Sample (Name);

-- ProductionPhase and RouteOfAdministration are the numbers of the enums in TN.HealthPortal.Logic.DTOs/Enums.
INSERT INTO VaccinationSchemes (Id, FarmBlnNumber, ProductionPhase, PigCategory, PathogenName, ProductName, Dose, Timing, RouteOfAdministration, CreatedAt, CreatedByEmployeeCode, UpdatedAt, UpdatedByEmployeeCode)
SELECT NEWID(), BlnNumber, ProductionPhase, PigCategory, PathogenName, ProductName, Dose, Timing, 0, @now, @vet, @now, @vet
FROM Farms CROSS JOIN (VALUES
    (4, 'Gilts', 'PRRS virus', 'PRRS vaccine', '2 ml', 'Week 10 and 14'),
    (4, 'Gilts', 'Porcine parvovirus', 'Parvovirus vaccine', '2 ml', '6 and 3 weeks before mating'),
    (3, 'Sows', 'Swine influenza virus', 'Swine influenza vaccine', '2 ml', 'Every 4 months'),
    (3, 'Sows', 'Escherichia coli', 'E. coli vaccine', '2 ml', '3 weeks before farrowing'),
    (1, 'Sows', 'Erysipelas', 'Erysipelas vaccine', '2 ml', 'Day 10 after farrowing'),
    (1, 'Piglets', 'Mycoplasma', 'Mycoplasma vaccine', '1 ml', 'Day 21'),
    (1, 'Piglets', 'Porcine circovirus', 'Circovirus vaccine', '1 ml', 'Day 21')
) AS Sample (ProductionPhase, PigCategory, PathogenName, ProductName, Dose, Timing)
WHERE BlnNumber <> '004758';

INSERT INTO DewormingSchemes (Id, FarmBlnNumber, ProductionPhase, PigCategory, ProductName, Dose, Timing, RouteOfAdministration, CreatedAt, CreatedByEmployeeCode, UpdatedAt, UpdatedByEmployeeCode)
SELECT NEWID(), BlnNumber, ProductionPhase, PigCategory, ProductName, Dose, Timing, RouteOfAdministration, @now, @vet, @now, @vet
FROM Farms CROSS JOIN (VALUES
    (4, 'Gilts', 'Worm treatment, powder', '5 g', 'Week 12', 1),
    (3, 'Sows', 'Worm treatment, injection', '3 ml', '2 weeks before farrowing', 0)
) AS Sample (ProductionPhase, PigCategory, ProductName, Dose, Timing, RouteOfAdministration)
WHERE BlnNumber <> '004758';

COMMIT;
