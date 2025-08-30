# Online Examination System

This is a full-stack online examination system built with ASP.NET Core 6 Web API, SQL Server, Entity Framework Core, React.js, and Tailwind CSS.

## Features

- Role-based authentication and authorization (Admin, Teacher, Student)
- JWT-based login/signup with password hashing
- Admins can manage users and roles
- Teachers can create, edit, and delete exams and questions
- Students can register for and attempt exams with a countdown timer
- Automatic result evaluation
- Downloadable PDF and Excel reports of exam results
- Modern, responsive, and mobile-friendly UI

## Prerequisites

- .NET 6 SDK
- Node.js and npm
- SQL Server

## How to Run

### Backend

1.  **Configure the database connection:**

    - Open the `OnlineExaminationSystem/appsettings.json` file.
    - Replace `"your_server_name"` with your SQL Server instance name in the `DefaultConnection` string.

2.  **Apply database migrations:**

    - Open a terminal in the root of the project.
    - Run the following command to apply the database migrations:
      ```
      dotnet ef database update -p OnlineExaminationSystem
      ```

3.  **Run the backend server:**
    - Run the following command to start the backend server:
      ```
      dotnet run --project OnlineExaminationSystem
      ```
    - The backend server will be running on `https://localhost:7053`.

### Frontend

1.  **Install npm packages:**

    - Open a new terminal in the `online-examination-system-client` directory.
    - Run the following command to install the npm packages:
      ```
      npm install
      ```

2.  **Run the frontend server:**
    - Run the following command to start the frontend server:
      ```
      npm start
      ```
    - The frontend server will be running on `http://localhost:3000`.

## Usage

- **Admin:**
  - Username: `admin`
  - Password: `admin`
- **Teacher:**
  - Username: `teacher`
  - Password: `teacher`
- **Student:**
  - Username: `student`
  - Password: `student`
