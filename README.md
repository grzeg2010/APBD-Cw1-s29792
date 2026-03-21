# Uczelniana wypożyczalnia sprzętu IT

## Section for me

### Requirements:
- [x] (🟩OBJECT) _abstract_ equipment
  - [x] (🔺property) _static_ idGenerator
  - [x] (🔺property) id
  - [x] (🔺property) name
  - [x] (🔺property) availability
  - [x] (🟩OBJECT) laptop
    - [x] (🔺property) 2 custom properties
  - [x] (🟩OBJECT) projector
    - [x] (🔺property) 2 custom properties
  - [x] (🟩OBJECT) camera
    - [x] (🔺property) 2 custom properties
---
- [ ] (🟩OBJECT) _abstract_ user
  - [ ] (🔺property) id
  - [ ] (🔺property) name
  - [ ] (🔺property) surname
  - [ ] (🔺property) /type
  - [ ] (🔺constraint) if currentRentals >= maxRentals --> cannot rent
  - [ ] (🟩OBJECT) student
    - [ ] (🔺constraint) _static_ maxRentals = 2
  - [ ] (🟩OBJECT) employee
    - [ ] (🔺constraint) _static_ maxRentals = 5
---
- [ ] (🟩OBJECT) rental
  - [ ] (🔺property) rentingUserId
  - [ ] (🔺property) equipmentId
  - [ ] (🔺property) rentingStartTime
  - [ ] (🔺property) /calculated return time
  - [ ] (🔺property) real return time
  - [ ] (🔺property) /rentedFor
  - [ ] (🔺property) /isReturnedOnTime
  - [ ] (🔺property) basePrice
  - [ ] (🔺property) [0..1]penalty
  - [ ] (🔺description) if realReturnTime > calculatedReturnTime --> countPenalty
---
- [ ] (🟩OBJECT) service (program business logic)
-
  - [ ] (🟩OBJECT)ReportService
    - [ ] (🔵method) listEquipment()
    - [ ] (🔵method) listAvailableEquipment()
    - [ ] (🔵method) listCurrentlyRentedEquipment()
    - [ ] (🔵method) listExpiredRentals()
    - [ ] (🔵method) generateReport()
  - [ ] (🟩OBJECT)RentingService
    - [ ] (🔺description) Reguły naliczania kary i limity użytkowników mają być zapisane w kodzie w sposób czytelny i
      łatwy do zmiany.
    - [ ] (🔵method) rentEquipment()
      - [ ] (🔺constraint) if availability = false --> cannot rent
    - [ ] (🔵method) returnEquipment()
  - [ ] (🟩OBJECT) EquipmentService
    - [ ] (🔵method) addEquipment()
    - [ ] (🔵method) setUnavailable()
  - [ ] (🟩OBJECT) UserService
    - [ ] (🔵method) addUser()