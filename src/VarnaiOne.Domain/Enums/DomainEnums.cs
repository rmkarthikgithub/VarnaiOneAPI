namespace VarnaiOne.Domain.Enums;

public enum Gender
{
    Male = 1,
    Female = 2,
    Other = 3
}

public enum FamilyRelationship
{
    Self = 1,
    Spouse = 2,
    Son = 3,
    Daughter = 4,
    Father = 5,
    Mother = 6,
    Brother = 7,
    Sister = 8,
    Grandfather = 9,
    Grandmother = 10,
    Other = 99
}

public enum ExpenseFrequencyType
{
    OneTime = 1,
    Weekly = 2,
    Monthly = 3,
    Quarterly = 4,
    Yearly = 5
}

public enum PurchaseChannel
{
    Online = 1,
    Shop = 2
}

public enum LendTransactionType
{
    Lent = 1,
    Borrowed = 2
}

public enum LendStatus
{
    Open = 1,
    Partial = 2,
    Settled = 3,
    Overdue = 4
}

public enum LoanType
{
    Home = 1,
    Personal = 2,
    Vehicle = 3,
    Education = 4,
    Gold = 5,
    ConsumerEmi = 6,
    Other = 99
}

public enum InterestType
{
    Reducing = 1,
    Flat = 2,
    Simple = 3
}

public enum LoanStatus
{
    Active = 1,
    Closed = 2,
    Foreclosed = 3,
    Defaulted = 4
}

public enum EmiPaymentStatus
{
    Pending = 1,
    Paid = 2,
    Overdue = 3,
    Skipped = 4
}

public enum CreditCardStatus
{
    Active = 1,
    Blocked = 2,
    Closed = 3
}

public enum CreditCardStatementStatus
{
    Unpaid = 1,
    MinimumPaid = 2,
    PartialPaid = 3,
    Paid = 4
}

public enum ChitShareMethod
{
    AllMembers = 1,
    RemainingMembers = 2
}

public enum ChitFundStatus
{
    Active = 1,
    Completed = 2,
    Closed = 3
}

public enum BuildingProjectType
{
    HouseConstruction = 1,
    CommercialConstruction = 2,
    HouseRenovation = 3,
    CommercialRenovation = 4,
    Extension = 5,
    RepairAndPainting = 6,
    Interior = 7,
    Other = 99
}

public enum BuildingProjectStatus
{
    Planning = 1,
    InProgress = 2,
    OnHold = 3,
    Completed = 4
}

public enum InsurancePolicyType
{
    Health = 1,
    TermLife = 2,
    Endowment = 3,
    Accident = 4,
    Home = 5,
    Vehicle = 6,
    Other = 99
}

public enum PaymentFrequency
{
    Monthly = 1,
    Quarterly = 2,
    HalfYearly = 3,
    Yearly = 4,
    Single = 5
}

public enum PolicyStatus
{
    Active = 1,
    Lapsed = 2,
    Matured = 3,
    Cancelled = 4
}

public enum BankAccountType
{
    Savings = 1,
    Current = 2,
    Salary = 3,
    NRE = 4,
    NRO = 5,
    Other = 99
}

public enum InvestmentAssetType
{
    FixedDeposit = 1,
    RecurringDeposit = 2,
    MutualFund = 3,
    Stock = 4,
    Gold = 5,
    PPF = 6,
    EPF = 7,
    Chit = 8,
    Bond = 9,
    NPS = 10,
    Other = 99
}

public enum InvestmentStatus
{
    Active = 1,
    Matured = 2,
    Redeemed = 3,
    Closed = 4
}

public enum VehicleType
{
    Car = 1,
    Bike = 2,
    Scooter = 3,
    Cycle = 4,
    Other = 99
}

public enum VehicleServiceType
{
    Routine = 1,
    Repair = 2,
    Tyres = 3,
    Battery = 4,
    Insurance = 5,
    PUC = 6,
    Fuel = 7,
    Other = 99
}

public enum ApplianceCategory
{
    Kitchen = 1,
    Cooling = 2,
    Laundry = 3,
    Electronics = 4,
    Electrical = 5,
    Plumbing = 6,
    Other = 99
}

public enum BillStatus
{
    Pending = 1,
    Paid = 2,
    Overdue = 3
}

public enum SolarLogType
{
    Generation = 1,
    Cleaning = 2,
    Service = 3,
    InverterHealth = 4
}

public enum PropertyType
{
    Land = 1,
    Building = 2,
    House = 3,
    Apartment = 4,
    Commercial = 5
}

public enum LeaseStatus
{
    Active = 1,
    Expired = 2,
    Terminated = 3
}

public enum PropertyTransactionType
{
    RentReceived = 1,
    PropertyTax = 2,
    Maintenance = 3,
    SecurityDeposit = 4,
    Other = 99
}

public enum DirectoryRole
{
    ServiceExecutive = 1,
    Electrician = 2,
    Plumber = 3,
    Mechanic = 4,
    InsuranceAgent = 5,
    Technician = 6,
    Doctor = 7,
    Contractor = 8,
    SolarTechnician = 9,
    Other = 99
}

public enum TripStatus
{
    Planned = 1,
    Ongoing = 2,
    Completed = 3,
    Cancelled = 4
}

public enum ImportantDateType
{
    Birthday = 1,
    Anniversary = 2,
    Renewal = 3,
    Tax = 4,
    School = 5,
    Custom = 99
}

public enum RecurrenceInterval
{
    None = 0,
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Quarterly = 4,
    Yearly = 5
}

public enum DevicePlatform
{
    Android = 1,
    Web = 2,
    iOS = 3
}

public enum AuditAction
{
    Create = 1,
    Update = 2,
    Delete = 3,
    Reveal = 4,
    Export = 5,
    View = 6,
    AuthFailure = 7,
    Access = 8
}
