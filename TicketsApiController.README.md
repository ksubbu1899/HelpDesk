# TicketsApiController API Endpoints

This API controller provides endpoints for managing help desk tickets and their associated comments.

## Base Route

`/api/TicketsApi`

## Endpoints

### 1. Get All Tickets

- **Method:** GET
- **Route:** `/api/TicketsApi`
- **Description:** Retrieves all tickets, including their comments.
- **Response:**  
  - `Success`: true/false  
  - `Message`: status message  
  - `Data`: list of tickets

### 2. Get Ticket by ID

- **Method:** GET
- **Route:** `/api/TicketsApi/{id}`
- **Description:** Retrieves a specific ticket by its ID, including its comments.
- **Response:**  
  - `Success`: true/false  
  - `Message`: status message  
  - `Data`: ticket object

### 3. Create Ticket

- **Method:** POST
- **Route:** `/api/TicketsApi`
- **Description:** Creates a new ticket.
- **Request Body:**  
  - `Title` (string, required, max 100 chars)  
  - `Description` (string, max 500 chars)  
  - `Status` (string, optional)  
  - `Priority` (string, optional)  
  - `CreatedDate` (datetime, optional)  
  - `Comments` (collection, optional)
- **Response:**  
  - `Success`: true/false  
  - `Message`: status message  
  - `Data`: created ticket object

### 4. Update Ticket

- **Method:** PUT
- **Route:** `/api/TicketsApi/{id}`
- **Description:** Updates an existing ticket by ID.
- **Request Body:**  
  - Same as Create Ticket
- **Response:**  
  - `Success`: true/false  
  - `Message`: status message

### 5. Delete Ticket

- **Method:** DELETE
- **Route:** `/api/TicketsApi/{id}`
- **Description:** Deletes a ticket by ID.
- **Response:**  
  - `Success`: true/false  
  - `Message`: status message

## Response Format

All endpoints return an `ApiResponse<T>` object:
## Models

### Ticket

- `Id` (int)
- `Title` (string, required, max 100 chars)
- `Description` (string, max 500 chars)
- `Status` (string, optional)
- `Priority` (string, optional)
- `CreatedDate` (datetime, optional)
- `Comments` (collection of Comments)

### Comments

- `Id` (int)
- `Text` (string, required)
- `Author` (string)
- `TicketId` (int)
- `CreatedDate` (datetime)
- `Ticket` (Ticket object)

## Notes

- All endpoints require JSON request and response bodies.
- Validation errors will be returned in the `errors` field of the response.
