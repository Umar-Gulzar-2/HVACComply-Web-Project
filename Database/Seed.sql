IF NOT EXISTS (SELECT 1 FROM dbo.Companies WHERE Id = 'company_demo_001')
BEGIN
    INSERT INTO dbo.Companies (Id, Name, Address, Phone, Email, ContactName, TechnicianCount)
    VALUES ('company_demo_001', 'Summit Commercial HVAC', '4820 Industrial Parkway, Dallas, TX 75207', '(214) 555-0148', 'office@summitcommercial.example', 'Marcus Thompson', 4);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Projects WHERE CompanyId = 'company_demo_001')
BEGIN
    INSERT INTO dbo.Projects (Id, CompanyId, Name, Address, Status, Contact) VALUES
    ('proj_001', 'company_demo_001', 'Riverside Office Tower', '1200 Riverwalk Dr, Dallas, TX', 'active', 'Facilities — D. Chen'),
    ('proj_002', 'company_demo_001', 'Northgate Retail Center', '8900 N Central Expy, Dallas, TX', 'active', 'Property Mgr — S. Patel'),
    ('proj_003', 'company_demo_001', 'Harborview Medical Plaza', '3401 Harbor Blvd, Irving, TX', 'active', 'Building Ops — K. Nguyen'),
    ('proj_004', 'company_demo_001', 'Westfield Distribution Hub', '2200 W Airport Fwy, Irving, TX', 'inactive', 'Warehouse — R. Alvarez');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.AcModels WHERE CompanyId = 'company_demo_001')
BEGIN
    INSERT INTO dbo.AcModels (Id, CompanyId, Manufacturer, Model, EquipmentType, Capacity, Status) VALUES
    ('model_001', 'company_demo_001', 'Carrier', '48TC*24', 'Rooftop Unit', '20 tons', 'active'),
    ('model_002', 'company_demo_001', 'Trane', 'Precedent TKD', 'Rooftop Unit', '15 tons', 'active'),
    ('model_003', 'company_demo_001', 'Lennox', 'KCA*36', 'Rooftop Unit', '30 tons', 'active'),
    ('model_004', 'company_demo_001', 'Daikin', 'DCH*60', 'Split System', '5 tons', 'active');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.AcUnits WHERE CompanyId = 'company_demo_001')
BEGIN
    INSERT INTO dbo.AcUnits (Id, UnitNumber, CompanyId, ProjectId, ProjectName, ModelId, Manufacturer, ModelName, EquipmentType, SerialNumber, InstallDate, Refrigerant, FullCharge, Status) VALUES
    ('unit_001', 'HVAC-2026-0001', 'company_demo_001', 'proj_001', 'Riverside Office Tower', 'model_001', 'Carrier', '48TC*24', 'Rooftop Unit', 'SN-CAR-8841207', '2024-03-15', 'R-410A', '18.5 lbs', 'active'),
    ('unit_002', 'HVAC-2026-0002', 'company_demo_001', 'proj_001', 'Riverside Office Tower', 'model_002', 'Trane', 'Precedent TKD', 'Rooftop Unit', 'SN-TRN-5520193', '2024-06-02', 'R-410A', '22.0 lbs', 'active'),
    ('unit_003', 'HVAC-2026-0003', 'company_demo_001', 'proj_002', 'Northgate Retail Center', 'model_003', 'Lennox', 'KCA*36', 'Rooftop Unit', 'SN-LNX-7712045', '2025-01-20', 'R-454B', '26.5 lbs', 'active'),
    ('unit_004', 'HVAC-2026-0004', 'company_demo_001', 'proj_003', 'Harborview Medical Plaza', 'model_004', 'Daikin', 'DCH*60', 'Split System', 'SN-DAK-3309871', '2023-08-11', 'R-410A', '9.2 lbs', 'active');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.ServiceRecords WHERE CompanyId = 'company_demo_001')
BEGIN
    INSERT INTO dbo.ServiceRecords (Id, CompanyId, ProjectId, UnitNumber, ProjectName, Type, ServiceDate, Technician, WorkPerformed, RefrigerantAdded, Notes) VALUES
    ('svc_001', 'company_demo_001', 'proj_001', 'HVAC-2026-0001', 'Riverside Office Tower', 'Maintenance', '2026-11-12', 'James Rivera', 'Quarterly preventive maintenance. Cleaned coils, replaced filters, checked belt tension and electrical connections. All readings within normal range.', '0 lbs', 'System running normally. Next visit due Feb 2027.'),
    ('svc_002', 'company_demo_001', 'proj_001', 'HVAC-2026-0001', 'Riverside Office Tower', 'Refrigerant Service', '2026-10-28', 'James Rivera', 'Recovered and topped off refrigerant after low-charge alarm. Leak check performed at 350 psi. No leak found. Charged to nameplate specification.', '2.4 lbs R-410A', 'Monitor charge at next visit. If loss repeats, schedule detailed leak inspection.'),
    ('svc_003', 'company_demo_001', 'proj_002', 'HVAC-2026-0003', 'Northgate Retail Center', 'Repair', '2026-11-08', 'James Rivera', 'Replaced failed run capacitor and contactor. Verified compressor start and full cooling cycle. Customer confirmed normal operation.', '0 lbs', 'Old parts retained for inspection per company policy.'),
    ('svc_004', 'company_demo_001', 'proj_003', 'HVAC-2026-0004', 'Harborview Medical Plaza', 'Maintenance', '2026-10-30', 'James Rivera', 'Semi-annual maintenance. Coil wash, filter replacement, drain line flush, and full operational test.', '0 lbs', 'Drain pan shows light corrosion — monitor.'),
    ('inst_001', 'company_demo_001', 'proj_001', 'HVAC-2026-0001', 'Riverside Office Tower', 'Installation', '2024-03-15', 'James Rivera', 'First-time installation — Carrier 48TC*24 rooftop unit set, brazed, nitrogen pressure-tested, evacuated and commissioned. Registered as HVAC-2026-0001.', '—', 'Nameplate charge 18.5 lbs R-410A. Recorded on the appliance, not added during a service visit.'),
    ('inst_002', 'company_demo_001', 'proj_001', 'HVAC-2026-0002', 'Riverside Office Tower', 'Installation', '2024-06-02', 'James Rivera', 'First-time installation — Trane Precedent TKD rooftop unit set, brazed, nitrogen pressure-tested, evacuated and commissioned. Registered as HVAC-2026-0002.', '—', 'Nameplate charge 22.0 lbs R-410A. Recorded on the appliance, not added during a service visit.'),
    ('inst_003', 'company_demo_001', 'proj_002', 'HVAC-2026-0003', 'Northgate Retail Center', 'Installation', '2025-01-20', 'James Rivera', 'First-time installation — Lennox KCA*36 rooftop unit set, brazed, nitrogen pressure-tested, evacuated and commissioned. Registered as HVAC-2026-0003.', '—', 'Nameplate charge 26.5 lbs R-454B. Recorded on the appliance, not added during a service visit.'),
    ('inst_004', 'company_demo_001', 'proj_003', 'HVAC-2026-0004', 'Harborview Medical Plaza', 'Installation', '2023-08-11', 'James Rivera', 'First-time installation — Daikin DCH*60 split system set, line set brazed, pressure-tested, evacuated and commissioned. Registered as HVAC-2026-0004.', '—', 'Nameplate charge 9.2 lbs R-410A. Recorded on the appliance, not added during a service visit.');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.AttentionCases WHERE CompanyId = 'company_demo_001')
BEGIN
    INSERT INTO dbo.AttentionCases (Id, CompanyId, UnitNumber, ProjectName, Title, Reason, Status, Priority, Created, Technician) VALUES
    ('case_001', 'company_demo_001', 'HVAC-2026-0001', 'Riverside Office Tower', 'Refrigerant added — review recommended', 'Refrigerant was added on Oct 28, 2026. Please confirm leak-check documentation is complete.', 'open', 'medium', '2026-10-28', 'James Rivera'),
    ('case_002', 'company_demo_001', 'HVAC-2026-0004', 'Harborview Medical Plaza', 'Incomplete service information', 'Service record is missing test notes. Admin review is needed before this record is considered complete.', 'open', 'low', '2026-10-30', 'James Rivera');
END;
