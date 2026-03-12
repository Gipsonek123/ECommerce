# ECommerce

Web API for e-commerce system management.

---

## Database Configuration

To connect the application to your **PostgreSQL** database, add your connection string in the `appsettings.json` file under the `ConnectionStrings` section.

### Example

```json
"ConnectionStringToDatabase": "Host=localhost;Port=YourPort;Username=YourUsername;Password=YourPassword;Database=YourDatabase"
```

**Replace `YourPort`** with the port your PostgreSQL server is running on (default is `5432`, but it may be different on your system).  
**Replace `YourDatabase`**, **`YourUsername`**, and **`YourPassword`** with your PostgreSQL credentials.
