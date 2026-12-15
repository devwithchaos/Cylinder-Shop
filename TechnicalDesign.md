**What is this app?**

This is a comprehensive build of how I would’ve built the system that my current employer is using. The primary purpose of the software is to streamline operations in a hydraulic cylinder repair shop. 

**The major functionality will be built around:**

*   Managing Inventory - This is the “parts” side of the app, used for lookup, ordering, receiving, and serving as the source of truth for estimates.
    

*   Creating Estimates - Accessible by both “service” and “parts”, billing is assigned to estimated parts/labour but is kept as one instance.
    

*   Finalizing Invoices - Adding anything needing billing after the fact, print off or send to customer, once finalized the invoice is moved to an archive.
    

**Other Key Functionality**

*   CRUD interface for customers/parts/invoices.
    

*   Assigning technicians to jobs + tracking.
    

*   Modification of shop settings (Ex: shop rate)
    

**Database Tables**

**PK = \[RED\]**

**Parts**

**ID**, SupplierID, Number, Description, Cost

**Stock**

**PartID**, Quantity

**ReservedParts**

**WorkOrderID**, PartID, Quantity, Price

**Estimates**

**ID**, CustomerID, Amount, Hours, Status

**WorkOrders**

**ID**, EstimateID, EmployeeID, Amount, Hours, Status

**Invoices**

**ID**, CustomerID, WorkOrderID, Status

**Customers**

**ID**, Name, Cell, Email

**Employees**

**ID**, DepartmentID, Name

**Departments**

**ID**, Name

**Suppliers** 

**ID**, Name, Cell

**Chosen Stack**

*   Vue.JS
    

*   C#
    
*   ASP .NET Core
    

*   SQLite
    

**Functionality-Per-Department Breakdown**

**Parts**

The parts department’s functionality will be built around the process of: 

1.  Adding/removing parts to estimates/workorders.
    
2.  Creating new entries in inventory for newly stocked parts.
    
3.  Receiving parts inventory.
    

**Service**

The service department’s functionality will be built around the process of:

1.  Creating an estimate/workorder. 
    
2.  Assigning hours/technicians to estimates/workorders
    
3.  Finalizing necessary modifications + contacting customers.
    

**API Functions & Purposes**

**Parts**

\[GET\] GetPart(partID) => returns part from registrar given a partID.

\[POST\] CreateNewPart(number, description, cost) => Adds a new part to the registrar.

\[POST\] UpdatePartRegistrar(number, description, cost) => Updates fields in part registrar of part by given ID.

**Stock (Inventory Actual)**

\[GET\] GetPartStock(partID) => returns currently held stock of given part with partID.

\[POST\] ReservePartStock(workorderID, partID, quantity) => assigns partID with a workorder and quantity.

**Estimates**

\[POST\] CreateEstimate(customerID) => creates blank estimate for customer by ID 

\[GET\] GetEstimate(estimateID) => returns estimate with given ID

\[POST\] ModifyEstimateLineItem(EstimateID, number, qty) => Adds/Removes requested line item from estimate.

\[GET\] GetEstimatesByCustomer(customerID) => returns all estimates with given customerID

\[POST\]GraduateEstimate(estimateID) => archives estimate and creates workorder with estimate info.

**Workorders**

\[POST\] CreateWorkOrder(customerID) => creates a blank workorder for the customer by ID. 

\[GET\] GetWorkOrder(workorderID) => returns workorder with given ID.

\[GET\] GetWorkOrdersByCustomer(customerID) => returns all workorders with given customerID

\[POST\] ModifyWorkOrderLineItem(WorkOrderID, number, qty) => Adds/Removes requested line item from workorder.

**Customers**

\[GET\] GetCustomer(customerID) => returns the customer with customerID.

\[POST\] CreateCustomer(name, cell, email) => creates a new customer entry.

\[POST\] UpdateCustomer(customerID, name, cell, email) => updates customer info.

**Business Logic**

**Service**

Estimates exist as the starting point of the job lifecycle. An estimate is always the first state of a job.An estimate is initially created and serves as a quoting file to the customer. Once an estimate is approved outside of the application, the end-user can graduate the estimate to a work order.

Upon completion of the workorder, the end-user will input the amount of actual hours taken to complete the job. Then graduate the work order to an invoice, adding extra charges if actual time is over estimated time, and if the actual time is less than or equal to the estimate, charge the estimate.

Time charged to the customer is calculated by rounding to the closest 15min interval.

**Parts**

The parts department end-user receives a hand-written write-up of the dimensions to the parts needed, they then lookup in a physical book the part, to then record the found part number in the system.The first step after confirming part numbers is to open the estimate for the stated customer, and then to enter the part numbers.

Once the estimate is completed, it is sent back to the shop, which will ping a notification on the service end that the job is ready for customer input.

When the estimate is approved by the customer, the parts will either be pulled and delivered physically to the technician working on them, or ordered and upon this, the workorder will be changed to state “waiting on parts” by the parts end-user.

Once the parts are received and/or delivered to the tech, the parts-end-user will change the state to “ready to start”

**Professional Considerations**

Parts priced on estimates must invoice as their original amount, in the case that pricing is changed during the process of work.

**UX/UI**

The first screen users will see unless previously saved, is the login screen.Determined by their role, users will be presented with their respective screen (Parts or Service).

UI Design is intentionally minimalistic and structured into groups to increase inherent understanding and end-user speed.

Lighter tones for primary coloring and a brighter accent color for the notification alone, and for important buttons.

**Security Considerations**

API requires authenticated users to access, requests directly to the pages will redirect to login.

Invoices should be readonly after creation to ensure information integrity.