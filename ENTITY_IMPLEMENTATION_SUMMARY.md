# EV Backend - MongoDB Entity Classes Implementation

## Overview
Successfully implemented MongoDB entity classes for the EV Backend project with proper BSON attributes, validation annotations, and business logic.

## Dependencies Added
- **MongoDB.Bson 2.29.0** - Added to centralized package management
- **System.ComponentModel.Annotations 5.0.0** - For data validation attributes

## Entity Classes Implemented

### 1. User Entity (`Domain.Users.User`)
- **Purpose**: System users with administrative or operational access
- **Key Features**:
  - ObjectId-based MongoDB document ID
  - UserRole enum (Backoffice, StationOperator)
  - Password hashing support
  - Activity tracking with creation and last login dates
- **Business Rules**: Role-based access control

### 2. EVOwner Entity (`Domain.EVOwners.EVOwner`)
- **Purpose**: Electric Vehicle owners who book charging stations
- **Key Features**:
  - NIC as primary business identifier (unique)
  - Complete contact information (email, phone)
  - Account lifecycle management (creation, deactivation)
  - User reference for deactivation tracking
- **Business Rules**: NIC uniqueness, deactivation audit trail

### 3. ChargingStation Entity (`Domain.ChargingStations.ChargingStation`)
- **Purpose**: Physical charging stations with booking management
- **Key Features**:
  - Geographic location (latitude/longitude)
  - Station type (AC/DC charging)
  - Slot management (total vs available)
  - Embedded TimeSlot schedule
  - Creation audit trail
- **Business Rules**: 
  - Cannot be deactivated with active bookings
  - Real-time availability tracking

### 4. TimeSlot Entity (`Domain.ChargingStations.TimeSlot`)
- **Purpose**: Nested document for charging station availability
- **Key Features**:
  - Unique slot identifier
  - Time range definition
  - Availability status
  - EV owner booking reference
- **Business Rules**: Slot booking and release management

### 5. Booking Entity (`Domain.Bookings.Booking`)
- **Purpose**: Charging reservations with business rule enforcement
- **Key Features**:
  - Status workflow (Pending → Approved → InProgress → Completed)
  - QR code generation for approved bookings
  - Comprehensive audit trail
  - Cancellation tracking
- **Business Rules**:
  - 7-day advance booking window
  - 12-hour modification/cancellation notice
  - Status-based state transitions

## Enums Implemented

### UserRole
- `Backoffice` - Full system access
- `StationOperator` - Limited station management access

### StationType
- `AC` - Alternating Current (slower charging)
- `DC` - Direct Current (faster charging)

### BookingStatus
- `Pending` - Awaiting approval
- `Approved` - Ready for use
- `InProgress` - Charging session active
- `Completed` - Session finished
- `Cancelled` - Booking cancelled

## MongoDB Attributes Used

### Document Mapping
- `[BsonId]` - MongoDB document identifier
- `[BsonElement("fieldName")]` - Field name mapping
- `[BsonRepresentation(BsonType.ObjectId)]` - ObjectId representation
- `[BsonIgnoreIfNull]` - Optional field handling

### Date Handling
- `[BsonDateTimeOptions(Kind = DateTimeKind.Utc)]` - UTC date storage

### Data Validation
- `[Required]` - Mandatory fields
- `[StringLength(max, MinimumLength = min)]` - String constraints
- `[EmailAddress]` - Email format validation
- `[Phone]` - Phone number validation
- `[Range(min, max)]` - Numeric range validation

## Key Business Methods Implemented

### ChargingStation
- `BookTimeSlot()` - Books a specific time slot
- `ReleaseTimeSlot()` - Releases a booked slot
- `HasActiveBookings()` - Checks for active reservations
- `AddTimeSlot()` - Adds availability slots

### Booking
- `IsReservationWithinAllowedTimeframe()` - 7-day rule validation
- `CanBeModified()` - 12-hour modification window check
- `Approve()` - Approves booking with QR code
- `Cancel()` - Cancels with audit trail
- `StartCharging()` / `Complete()` - Session management
- `UpdateReservationTime()` - Time modification with validation

### EVOwner
- `Deactivate()` - Account deactivation with audit
- `FullName` property - Computed full name

## Build Status
✅ **All projects compile successfully**
✅ **MongoDB.Bson dependencies resolved**
✅ **No compilation errors**
✅ **All business rules implemented**

## Next Steps
1. Create repository interfaces for data access
2. Implement MongoDB context configuration
3. Add unit tests for entity business logic
4. Create API endpoints for CRUD operations

## Notes
- All entities inherit from `SharedKernel.Entity` for domain-driven design
- Proper constructor chaining for object initialization
- Comprehensive XML documentation for all classes and methods
- Following C# naming conventions and best practices
