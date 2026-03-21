# Uczelniana wypożyczalnia sprzętu IT

## Section for me

<style>
  o { color: #AEA; }
  pr { color: #FAA; }
  m { color: #AAE; }
</style>

### Requirements:
- [ ] (<o>OBJECT</o>) _abstract_ equipment
  - [ ] (<pr>property</pr>) _static_ idGenerator
  - [ ] (<pr>property</pr>) id
  - [ ] (<pr>property</pr>) name
  - [ ] (<pr>property</pr>) availability
  - [?] (<pr>property</pr>) _static_ sharedProperties
  - [ ] (<pr>constraint</pr>) if availability = false --> cannot rent
  - [ ] (<o>OBJECT</o>) laptop
    - [ ] (<pr>property</pr>) 2 custom properties
  - [ ] (<o>OBJECT</o>) projector
    - [ ] (<pr>property</pr>) 2 custom properties
  - [ ] (<o>OBJECT</o>) camera
    - [ ] (<pr>property</pr>) 2 custom properties
---
- [ ] (<o>OBJECT</o>) _abstract_ user
  - [ ] (<pr>property</pr>) id
  - [ ] (<pr>property</pr>) name
  - [ ] (<pr>property</pr>) surname
  - [ ] (<pr>property</pr>) /type
  - [ ] (<pr>constraint</pr>) if currentRentals >= maxRentals --> cannot rent
  - [ ] (<o>OBJECT</o>) student
    - [ ] (<pr>constraint</pr>) _static_ maxRentals = 2
  - [ ] (<o>OBJECT</o>) employee
    - [ ] (<pr>constraint</pr>) _static_ maxRentals = 5
---
- [ ] (<o>OBJECT</o>) rental
  - [ ] (<pr>property</pr>) rentingUserId
  - [ ] (<pr>property</pr>) equipmentId
  - [ ] (<pr>property</pr>) rentingStartTime
  - [ ] (<pr>property</pr>) /calculated return time
  - [ ] (<pr>property</pr>) real return time
  - [ ] (<pr>property</pr>) /rentedFor
  - [ ] (<pr>property</pr>) /isReturnedOnTime
  - [ ] (<pr>property</pr>) basePrice
  - [ ] (<pr>property</pr>) [0..1]penalty
  - [ ] (<pr>description</pr>) if realReturnTime > calculatedReturnTime --> countPenalty
---
- [ ] (<o>OBJECT</o>) service (program business logic)
- 
  - [ ] (<o>OBJECT</o>)ReportService
    - [ ] (<m>method</m>) listEquipment()
    - [ ] (<m>method</m>) listAvailableEquipment()
    - [ ] (<m>method</m>) listCurrentlyRentedEquipment()
    - [ ] (<m>method</m>) listExpiredRentals()
    - [ ] (<m>method</m>) generateReport()
  - [ ] (<o>OBJECT</o>)RentingService
    - [ ] (<pr>description</pr>) Reguły naliczania kary i limity użytkowników mają być zapisane w kodzie w sposób czytelny i
      łatwy do zmiany.
    - [ ] (<m>method</m>) rentEquipment()
    - [ ] (<m>method</m>) returnEquipment()
  - [ ] (<o>OBJECT</o>) EquipmentService
    - [ ] (<m>method</m>) addEquipment()
    - [ ] (<m>method</m>) setUnavailable()
  - [ ] (<o>OBJECT</o>) UserService
    - [ ] (<m>method</m>) addUser()