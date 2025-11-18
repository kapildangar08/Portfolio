# Admin Panel Guide

## 🚀 Quick Start

### 1. Start Backend
```powershell
cd backend
dotnet run
```

### 2. Start Frontend
```powershell
cd frontend
npm start
```

### 3. Access Admin Panel
Open browser and visit:
```
http://localhost:3000/admin/login
```

## 🔐 Login Credentials

- **Email:** `kapildangar08@gmail.com`
- **Password:** `kapil08dangar@`

## 📋 Features

### Admin Login Page
- Clean, modern login interface
- Email and password authentication
- Error handling
- Redirects to dashboard on success

### Admin Dashboard
- **Sidebar Navigation** with menu items
- **Three Data Views:**
  - **Contacts** - All contact form submissions
  - **Projects** - All portfolio projects
  - **Skills** - All skill categories
- **Auto-refresh** every 10 seconds
- **Manual refresh** button
- **Logout** button in sidebar
- **Protected routes** - Requires authentication

## 🎨 Dashboard Sections

### Contacts Table
- ID, Name, Email, Phone, Message, Submitted At
- Clickable email links
- Real-time updates

### Projects Table
- Title, Description, Tags, Links
- Tag badges
- Link buttons

### Skills Grid
- Card-based layout
- Skill categories with items
- Clean, organized display

## 🔒 Security

- Token-based authentication
- Protected API endpoints
- Auto-logout on token expiry (60 minutes)
- Redirects to login if unauthorized

## 📍 Routes

- `/` - Portfolio homepage
- `/admin/login` - Admin login page
- `/admin/dashboard` - Admin dashboard (protected)

## 🛠️ API Endpoints

### Authentication
- `POST /api/admin/login` - Admin login
- `GET /api/admin/validate?token=...` - Validate token
- `GET /api/admin/dashboard?token=...` - Get dashboard data

## 📱 Responsive Design

- Desktop: Full sidebar and table view
- Tablet: Optimized layout
- Mobile: Collapsible sidebar, scrollable tables

## 🔄 Auto-Refresh

Dashboard automatically refreshes data every 10 seconds to show latest submissions.

## 🚪 Logout

Click the "Logout" button in the sidebar footer to log out and return to login page.

---

**Admin Panel is ready to use!** 🎉



