# ER Diagram

```mermaid
erDiagram
    EMPLOYEES ||--o{ ATTENDANCE : has
    EMPLOYEES ||--o{ LEAVE_REQUESTS : requests
    
    EMPLOYEES {
        int ID PK
        string Name
        string Email
        string Password
        string Role
    }
    
    ATTENDANCE {
        int ID PK
        int EmployeeID FK
        datetime Date
        string Status
    }
    
    LEAVE_REQUESTS {
        int ID PK
        int EmployeeID FK
        datetime FromDate
        datetime ToDate
        string Reason
        string Status
        datetime AppliedDate
    }
```