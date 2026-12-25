-- Motora optional reference data seed script
--
-- Seeds canonical, non-sensitive reference data that the Motora application expects.
-- It does NOT create application users, admin accounts, passwords, or transactional data.
-- It is optional and idempotent: existing rows are kept, and only missing rows are inserted.
--
-- Seeded tables:
--   Roles            6 rows (exact IDs required by RoleEnum: 1 Pending ... 6 Accountant)
--   VehicleTypes     5 rows (Car, Motorcycle, Van, Truck, Bus)
--   FuelTypes        5 rows (Petrol, Diesel, LPG, Hybrid, Electric)
--   PaymentMethods   6 rows (Cash, Bank Transfer, Credit Card, Debit Card, Mobile Payment, Cheque)
--   VehicleCompanies 123 rows (vehicle makes)
--   VehicleModels    180 rows (models mapped to make and vehicle type)
--
-- Run after the baseline scripts (and any pending incremental updates). The baseline remains
-- schema-only and unchanged. See Database/README.md for the full fresh-install instructions,
-- including how to create the first verified admin user after running this script.
--
-- The script targets the database name [Motora]. If you use a different database name,
-- update [Motora] here consistently with the baseline scripts.

USE [Motora];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    -- Roles: IDs must match Shared/Enums/RoleEnum.cs exactly.
    SET IDENTITY_INSERT [dbo].[Roles] ON;

    INSERT INTO [dbo].[Roles] ([Id], [Name])
    SELECT src.[Id], src.[Name]
    FROM (VALUES
        (1, N'Pending'),
        (2, N'Admin'),
        (3, N'Manager'),
        (4, N'Mechanic'),
        (5, N'Receptionist'),
        (6, N'Accountant')
    ) AS src([Id], [Name])
    WHERE NOT EXISTS (
        SELECT 1
        FROM [dbo].[Roles] AS existing
        WHERE existing.[Id] = src.[Id] OR existing.[Name] = src.[Name]
    );

    SET IDENTITY_INSERT [dbo].[Roles] OFF;

    IF (
        SELECT COUNT(*)
        FROM [dbo].[Roles] AS existing
        WHERE (existing.[Id] = 1 AND existing.[Name] = N'Pending')
           OR (existing.[Id] = 2 AND existing.[Name] = N'Admin')
           OR (existing.[Id] = 3 AND existing.[Name] = N'Manager')
           OR (existing.[Id] = 4 AND existing.[Name] = N'Mechanic')
           OR (existing.[Id] = 5 AND existing.[Name] = N'Receptionist')
           OR (existing.[Id] = 6 AND existing.[Name] = N'Accountant')
    ) <> 6
    BEGIN
        THROW 51000, N'Roles contains rows that conflict with the required RoleEnum IDs or names. Resolve the conflict before seeding.', 1;
    END;

    -- Vehicle types (used by VehicleModels and vehicle forms).
    INSERT INTO [dbo].[VehicleTypes] ([Name])
    SELECT src.[Name]
    FROM (VALUES
        (N'Car'),
        (N'Motorcycle'),
        (N'Van'),
        (N'Truck'),
        (N'Bus')
    ) AS src([Name])
    WHERE NOT EXISTS (
        SELECT 1 FROM [dbo].[VehicleTypes] AS existing WHERE existing.[Name] = src.[Name]
    );

    -- Fuel types (used by vehicle forms and vehicle-fuel records).
    INSERT INTO [dbo].[FuelTypes] ([Name])
    SELECT src.[Name]
    FROM (VALUES
        (N'Petrol'),
        (N'Diesel'),
        (N'LPG'),
        (N'Hybrid'),
        (N'Electric')
    ) AS src([Name])
    WHERE NOT EXISTS (
        SELECT 1 FROM [dbo].[FuelTypes] AS existing WHERE existing.[Name] = src.[Name]
    );

    -- Payment methods (can also be added later through the application).
    INSERT INTO [dbo].[PaymentMethods] ([Name], [Description], [IsActive], [CreatedAt], [UpdatedAt])
    SELECT src.[Name], NULL, 1, SYSUTCDATETIME(), NULL
    FROM (VALUES
        (N'Cash'),
        (N'Bank Transfer'),
        (N'Credit Card'),
        (N'Debit Card'),
        (N'Mobile Payment'),
        (N'Cheque')
    ) AS src([Name])
    WHERE NOT EXISTS (
        SELECT 1 FROM [dbo].[PaymentMethods] AS existing WHERE existing.[Name] = src.[Name]
    );

    -- Vehicle companies (makes).
    INSERT INTO [dbo].[VehicleCompanies] ([CompanyName])
    SELECT src.[CompanyName]
    FROM (VALUES
        (N'Toyota'),
        (N'Volkswagen'),
        (N'Renault'),
        (N'Peugeot'),
        (N'Citroen'),
        (N'Dacia'),
        (N'Fiat'),
        (N'Ford'),
        (N'Opel'),
        (N'Chevrolet'),
        (N'Honda'),
        (N'Nissan'),
        (N'Mazda'),
        (N'Mitsubishi'),
        (N'Suzuki'),
        (N'Subaru'),
        (N'Hyundai'),
        (N'Kia'),
        (N'Genesis'),
        (N'BMW'),
        (N'Mercedes-Benz'),
        (N'Audi'),
        (N'Volvo'),
        (N'Skoda'),
        (N'SEAT'),
        (N'Cupra'),
        (N'Lexus'),
        (N'Infiniti'),
        (N'Jaguar'),
        (N'Land Rover'),
        (N'Porsche'),
        (N'Tesla'),
        (N'Alfa Romeo'),
        (N'Lancia'),
        (N'Maserati'),
        (N'Ferrari'),
        (N'Lamborghini'),
        (N'Aston Martin'),
        (N'Bentley'),
        (N'Rolls-Royce'),
        (N'Mini'),
        (N'McLaren'),
        (N'Lotus'),
        (N'Saab'),
        (N'Smart'),
        (N'Geely'),
        (N'Chery'),
        (N'Changan'),
        (N'MG'),
        (N'Great Wall'),
        (N'Haval'),
        (N'JAC'),
        (N'Jetour'),
        (N'GAC'),
        (N'Dongfeng'),
        (N'BAIC'),
        (N'FAW'),
        (N'DFSK'),
        (N'BYD'),
        (N'Lynk & Co'),
        (N'Omoda'),
        (N'Exeed'),
        (N'Zeekr'),
        (N'Tata'),
        (N'Mahindra'),
        (N'Daewoo'),
        (N'Yamaha'),
        (N'Kawasaki'),
        (N'KTM'),
        (N'Ducati'),
        (N'Harley-Davidson'),
        (N'Triumph'),
        (N'Royal Enfield'),
        (N'Aprilia'),
        (N'Piaggio'),
        (N'Vespa'),
        (N'SYM'),
        (N'Kymco'),
        (N'Benelli'),
        (N'CFMoto'),
        (N'Husqvarna'),
        (N'Moto Guzzi'),
        (N'Indian Motorcycle'),
        (N'Scania'),
        (N'MAN'),
        (N'DAF'),
        (N'Iveco'),
        (N'Hino'),
        (N'Fuso'),
        (N'UD Trucks'),
        (N'Mack'),
        (N'Kenworth'),
        (N'Peterbilt'),
        (N'Freightliner'),
        (N'International'),
        (N'Sinotruk'),
        (N'Shacman'),
        (N'Foton'),
        (N'Ashok Leyland'),
        (N'Setra'),
        (N'Neoplan'),
        (N'Irizar'),
        (N'Temsa'),
        (N'Otokar'),
        (N'Higer'),
        (N'Yutong'),
        (N'King Long'),
        (N'Golden Dragon'),
        (N'Zhongtong'),
        (N'Caterpillar'),
        (N'Komatsu'),
        (N'JCB'),
        (N'John Deere'),
        (N'New Holland'),
        (N'Case IH'),
        (N'Massey Ferguson'),
        (N'Kubota'),
        (N'Deutz-Fahr'),
        (N'Claas'),
        (N'Fendt'),
        (N'Liebherr'),
        (N'Hitachi'),
        (N'Doosan')
    ) AS src([CompanyName])
    WHERE NOT EXISTS (
        SELECT 1 FROM [dbo].[VehicleCompanies] AS existing WHERE existing.[CompanyName] = src.[CompanyName]
    );

    -- Vehicle models, resolved to the parent company and vehicle type by their unique names.
    INSERT INTO [dbo].[VehicleModels] ([ModelName], [CompanyId], [VehicleTypeId])
    SELECT src.[ModelName], company.[Id], vehicleType.[Id]
    FROM (VALUES
        (N'Yaris', N'Toyota', N'Car'),
        (N'Corolla', N'Toyota', N'Car'),
        (N'Camry', N'Toyota', N'Car'),
        (N'RAV4', N'Toyota', N'Car'),
        (N'Land Cruiser', N'Toyota', N'Car'),
        (N'Hilux', N'Toyota', N'Truck'),
        (N'Golf', N'Volkswagen', N'Car'),
        (N'Polo', N'Volkswagen', N'Car'),
        (N'Passat', N'Volkswagen', N'Car'),
        (N'Tiguan', N'Volkswagen', N'Car'),
        (N'Caddy', N'Volkswagen', N'Van'),
        (N'Transporter', N'Volkswagen', N'Van'),
        (N'Crafter', N'Volkswagen', N'Van'),
        (N'Amarok', N'Volkswagen', N'Truck'),
        (N'Clio', N'Renault', N'Car'),
        (N'Megane', N'Renault', N'Car'),
        (N'Captur', N'Renault', N'Car'),
        (N'Kadjar', N'Renault', N'Car'),
        (N'Koleos', N'Renault', N'Car'),
        (N'Kangoo', N'Renault', N'Van'),
        (N'Trafic', N'Renault', N'Van'),
        (N'Master', N'Renault', N'Van'),
        (N'208', N'Peugeot', N'Car'),
        (N'308', N'Peugeot', N'Car'),
        (N'408', N'Peugeot', N'Car'),
        (N'508', N'Peugeot', N'Car'),
        (N'2008', N'Peugeot', N'Car'),
        (N'3008', N'Peugeot', N'Car'),
        (N'5008', N'Peugeot', N'Car'),
        (N'Partner', N'Peugeot', N'Van'),
        (N'Expert', N'Peugeot', N'Van'),
        (N'Boxer', N'Peugeot', N'Van'),
        (N'C1', N'Citroen', N'Car'),
        (N'C3', N'Citroen', N'Car'),
        (N'C4', N'Citroen', N'Car'),
        (N'C5', N'Citroen', N'Car'),
        (N'C3 Aircross', N'Citroen', N'Car'),
        (N'C5 Aircross', N'Citroen', N'Car'),
        (N'Berlingo', N'Citroen', N'Van'),
        (N'Jumpy', N'Citroen', N'Van'),
        (N'Jumper', N'Citroen', N'Van'),
        (N'Logan', N'Dacia', N'Car'),
        (N'Sandero', N'Dacia', N'Car'),
        (N'Duster', N'Dacia', N'Car'),
        (N'Lodgy', N'Dacia', N'Car'),
        (N'Dokker', N'Dacia', N'Van'),
        (N'Spring', N'Dacia', N'Car'),
        (N'Jogger', N'Dacia', N'Car'),
        (N'500', N'Fiat', N'Car'),
        (N'Panda', N'Fiat', N'Car'),
        (N'Punto', N'Fiat', N'Car'),
        (N'Tipo', N'Fiat', N'Car'),
        (N'Doblo', N'Fiat', N'Van'),
        (N'Fiorino', N'Fiat', N'Van'),
        (N'Ducato', N'Fiat', N'Van'),
        (N'Fiesta', N'Ford', N'Car'),
        (N'Focus', N'Ford', N'Car'),
        (N'Mondeo', N'Ford', N'Car'),
        (N'Mustang', N'Ford', N'Car'),
        (N'Kuga', N'Ford', N'Car'),
        (N'Explorer', N'Ford', N'Car'),
        (N'Ranger', N'Ford', N'Truck'),
        (N'Transit', N'Ford', N'Van'),
        (N'Transit Connect', N'Ford', N'Van'),
        (N'i10', N'Hyundai', N'Car'),
        (N'i20', N'Hyundai', N'Car'),
        (N'i30', N'Hyundai', N'Car'),
        (N'Accent', N'Hyundai', N'Car'),
        (N'Elantra', N'Hyundai', N'Car'),
        (N'Sonata', N'Hyundai', N'Car'),
        (N'Tucson', N'Hyundai', N'Car'),
        (N'Santa Fe', N'Hyundai', N'Car'),
        (N'Kona', N'Hyundai', N'Car'),
        (N'H-1', N'Hyundai', N'Van'),
        (N'Staria', N'Hyundai', N'Van'),
        (N'Picanto', N'Kia', N'Car'),
        (N'Rio', N'Kia', N'Car'),
        (N'Cerato', N'Kia', N'Car'),
        (N'Sportage', N'Kia', N'Car'),
        (N'Sorento', N'Kia', N'Car'),
        (N'Carnival', N'Kia', N'Van'),
        (N'1 Series', N'BMW', N'Car'),
        (N'2 Series', N'BMW', N'Car'),
        (N'3 Series', N'BMW', N'Car'),
        (N'4 Series', N'BMW', N'Car'),
        (N'5 Series', N'BMW', N'Car'),
        (N'7 Series', N'BMW', N'Car'),
        (N'X1', N'BMW', N'Car'),
        (N'X3', N'BMW', N'Car'),
        (N'X5', N'BMW', N'Car'),
        (N'X6', N'BMW', N'Car'),
        (N'A-Class', N'Mercedes-Benz', N'Car'),
        (N'C-Class', N'Mercedes-Benz', N'Car'),
        (N'E-Class', N'Mercedes-Benz', N'Car'),
        (N'S-Class', N'Mercedes-Benz', N'Car'),
        (N'GLA', N'Mercedes-Benz', N'Car'),
        (N'GLC', N'Mercedes-Benz', N'Car'),
        (N'GLE', N'Mercedes-Benz', N'Car'),
        (N'Vito', N'Mercedes-Benz', N'Van'),
        (N'Sprinter', N'Mercedes-Benz', N'Van'),
        (N'Actros', N'Mercedes-Benz', N'Truck'),
        (N'Atego', N'Mercedes-Benz', N'Truck'),
        (N'Citaro', N'Mercedes-Benz', N'Bus'),
        (N'A1', N'Audi', N'Car'),
        (N'A3', N'Audi', N'Car'),
        (N'A4', N'Audi', N'Car'),
        (N'A5', N'Audi', N'Car'),
        (N'A6', N'Audi', N'Car'),
        (N'A8', N'Audi', N'Car'),
        (N'Q3', N'Audi', N'Car'),
        (N'Q5', N'Audi', N'Car'),
        (N'Q7', N'Audi', N'Car'),
        (N'Q8', N'Audi', N'Car'),
        (N'S60', N'Volvo', N'Car'),
        (N'S90', N'Volvo', N'Car'),
        (N'V60', N'Volvo', N'Car'),
        (N'V90', N'Volvo', N'Car'),
        (N'XC40', N'Volvo', N'Car'),
        (N'XC60', N'Volvo', N'Car'),
        (N'XC90', N'Volvo', N'Car'),
        (N'FH', N'Volvo', N'Truck'),
        (N'FM', N'Volvo', N'Truck'),
        (N'9700', N'Volvo', N'Bus'),
        (N'Micra', N'Nissan', N'Car'),
        (N'Sunny', N'Nissan', N'Car'),
        (N'Sentra', N'Nissan', N'Car'),
        (N'Altima', N'Nissan', N'Car'),
        (N'Juke', N'Nissan', N'Car'),
        (N'Qashqai', N'Nissan', N'Car'),
        (N'X-Trail', N'Nissan', N'Car'),
        (N'Patrol', N'Nissan', N'Car'),
        (N'Navara', N'Nissan', N'Truck'),
        (N'NV200', N'Nissan', N'Van'),
        (N'Civic', N'Honda', N'Car'),
        (N'Accord', N'Honda', N'Car'),
        (N'Jazz', N'Honda', N'Car'),
        (N'CR-V', N'Honda', N'Car'),
        (N'HR-V', N'Honda', N'Car'),
        (N'CB500F', N'Honda', N'Motorcycle'),
        (N'CBR600RR', N'Honda', N'Motorcycle'),
        (N'CBR1000RR', N'Honda', N'Motorcycle'),
        (N'Africa Twin', N'Honda', N'Motorcycle'),
        (N'PCX', N'Honda', N'Motorcycle'),
        (N'MT-07', N'Yamaha', N'Motorcycle'),
        (N'MT-09', N'Yamaha', N'Motorcycle'),
        (N'MT-10', N'Yamaha', N'Motorcycle'),
        (N'YZF-R1', N'Yamaha', N'Motorcycle'),
        (N'YZF-R6', N'Yamaha', N'Motorcycle'),
        (N'NMAX', N'Yamaha', N'Motorcycle'),
        (N'TMAX', N'Yamaha', N'Motorcycle'),
        (N'Ninja 400', N'Kawasaki', N'Motorcycle'),
        (N'Ninja 650', N'Kawasaki', N'Motorcycle'),
        (N'Ninja ZX-6R', N'Kawasaki', N'Motorcycle'),
        (N'Ninja ZX-10R', N'Kawasaki', N'Motorcycle'),
        (N'Z650', N'Kawasaki', N'Motorcycle'),
        (N'Z900', N'Kawasaki', N'Motorcycle'),
        (N'Duke 390', N'KTM', N'Motorcycle'),
        (N'Duke 790', N'KTM', N'Motorcycle'),
        (N'Duke 1290', N'KTM', N'Motorcycle'),
        (N'RC 390', N'KTM', N'Motorcycle'),
        (N'Monster', N'Ducati', N'Motorcycle'),
        (N'Panigale V2', N'Ducati', N'Motorcycle'),
        (N'Panigale V4', N'Ducati', N'Motorcycle'),
        (N'Multistrada', N'Ducati', N'Motorcycle'),
        (N'Scrambler', N'Ducati', N'Motorcycle'),
        (N'R-Series', N'Scania', N'Truck'),
        (N'S-Series', N'Scania', N'Truck'),
        (N'P-Series', N'Scania', N'Truck'),
        (N'G-Series', N'Scania', N'Truck'),
        (N'TGX', N'MAN', N'Truck'),
        (N'TGS', N'MAN', N'Truck'),
        (N'TGM', N'MAN', N'Truck'),
        (N'TGL', N'MAN', N'Truck'),
        (N'XF', N'DAF', N'Truck'),
        (N'XG', N'DAF', N'Truck'),
        (N'CF', N'DAF', N'Truck'),
        (N'Daily', N'Iveco', N'Van'),
        (N'Eurocargo', N'Iveco', N'Truck'),
        (N'S-Way', N'Iveco', N'Truck'),
        (N'Stralis', N'Iveco', N'Truck')
    ) AS src([ModelName], [CompanyName], [VehicleTypeName])
    INNER JOIN [dbo].[VehicleCompanies] AS company
        ON company.[CompanyName] = src.[CompanyName]
    INNER JOIN [dbo].[VehicleTypes] AS vehicleType
        ON vehicleType.[Name] = src.[VehicleTypeName]
    WHERE NOT EXISTS (
        SELECT 1
        FROM [dbo].[VehicleModels] AS existing
        WHERE existing.[CompanyId] = company.[Id]
          AND existing.[ModelName] = src.[ModelName]
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    BEGIN TRY
        SET IDENTITY_INSERT [dbo].[Roles] OFF;
    END TRY
    BEGIN CATCH
    END CATCH;

    THROW;
END CATCH;
GO