# Raqmiya - Digital Marketplace Platform

<div align="center">

![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![C#](https://img.shields.io/badge/C%23-12.0-blue)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-red)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.0-blueviolet)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-orange)

A comprehensive digital marketplace platform built with ASP.NET Core MVC, designed for creators, artists, and entrepreneurs to sell digital products online.

</div>

## 📋 Overview

Raqmiya is a feature-rich digital marketplace that enables content creators to sell digital products including downloads, courses, software licenses, and subscriptions. The platform provides secure authentication, product management, shopping cart functionality, order processing, and an intuitive user interface.

## 📸 Screenshots

<div align="center">

### Product Catalog
![Product Catalog](wwwroot/Screenshots/Screenshot%202025-11-01%20200334.png)

### Product Details
![Product Details](wwwroot/Screenshots/Screenshot%202025-11-01%20200444.png)

### Product Listing
![Product Listing](wwwroot/Screenshots/Screenshot%202025-11-01%20200513.png)

### Categories View
![Categories View](wwwroot/Screenshots/Screenshot%202025-11-01%20200757.png)

### Order Management
![Order Management](wwwroot/Screenshots/Screenshot%202025-11-01%20200948.png)

### Orders List
![Orders List](wwwroot/Screenshots/Screenshot%202025-11-01%20201103.png)

### User Authentication
![User Authentication](wwwroot/Screenshots/Screenshot%202025-11-01%20201203.png)

### Dashboard
![Dashboard](wwwroot/Screenshots/Screenshot%202025-11-01%20201243.png)

</div>

## ✨ Key Features

### 🔐 Authentication & User Management
- Secure user registration and login with password hashing and salt
- Role-based authentication (User and Creator roles)
- Cookie-based session management with configurable expiration
- Guest checkout support
- User profiles with customizable descriptions and images

### 🛍️ E-Commerce Features
- **Product Management**: Comprehensive product catalog with images, videos, and descriptions
- **Shopping Cart**: Persistent shopping cart with quantity management
- **Checkout System**: Complete checkout flow for both authenticated and guest users
- **Order Management**: Order tracking, history, and management for buyers and sellers
- **Licenses**: Automatic license generation and management for digital products
- **Offer Codes**: Discount codes with percentage or fixed amount pricing
- **Subscriptions**: Support for recurring subscription-based products
- **Product Variants**: Multiple product variants with different pricing

### 📦 Product Organization
- **Categories**: Hierarchical category system with parent-child relationships
- **Tags**: Flexible tagging system for products and categories
- **Product Status**: Draft, published, archived, and unlisted status management
- **Multiple Product Types**: Support for digital downloads, courses, and subscriptions

### 💬 Engagement Features
- **Reviews & Ratings**: User reviews with star ratings and comments
- **Wishlist**: Save favorite products for later
- **Product Views**: Track product view analytics
- **Posts**: Blog-like posts for creators to engage with their audience

### 🎨 User Interface
- Modern, responsive design with Bootstrap 5
- Dynamic navigation based on authentication state
- Static policy pages (Privacy Policy, Terms of Service, Cookie Policy)
- Custom CSS and JavaScript enhancements
- Professional UI/UX design

### 🗄️ Data Management
- Entity Framework Core with SQL Server
- Repository pattern for data access abstraction
- Database seeding with Bogus for development
- Comprehensive model relationships and navigation properties

### 📁 File Management
- File upload service for product assets
- Support for cover images and preview videos
- Multiple file attachments per product

## 🏗️ Architecture

### Technology Stack
- **Framework**: ASP.NET Core MVC (.NET 8.0)
- **Language**: C# 12
- **Database**: Microsoft SQL Server
- **ORM**: Entity Framework Core 8.0.17
- **Frontend**: Bootstrap 5, HTML5, CSS3, JavaScript
- **Authentication**: Cookie-based authentication
- **Testing Data**: Bogus (v35.6.0)

### Project Structure
```
RaqmiyaPrototypeMVC/
├── Controllers/          # MVC controllers for all features
├── Models/              # Entity models
├── Views/               # Razor views
├── Configurations/      # Entity Framework configurations
├── Data/                # Database context and seeding
├── Repository/          # Repository pattern implementation
│   ├── Repository_Interface/
│   └── Repos_Implementation/
├── Services/            # Business logic services
└── ViewModels/          # View models for data transfer
```

### Key Models
- **User**: Authentication and user profiles
- **Product**: Digital products with full metadata
- **Cart & CartItem**: Shopping cart functionality
- **Order**: Purchase orders and transactions
- **License**: Product access licenses
- **Category**: Hierarchical product organization
- **Tag**: Flexible product tagging
- **Review**: User reviews and ratings
- **OfferCode**: Discount code management
- **Subscription**: Recurring product access
- **Post**: Creator blog posts
- **WishlistItem**: User wishlist management
- **ProductView**: Analytics tracking

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- SQL Server (Express or higher)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd RaqmiyaPrototypeMVC
   ```

2. **Configure the database**
   - Update the connection string in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "connection": "Data Source=YOUR_SERVER;Initial Catalog=RaqmiyaDBMVC;Integrated Security=True;..."
     }
   }
   ```

3. **Run database migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the application**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`

### Database Seeding
The application automatically seeds the database with sample data on first launch, including:
- 10 users (mix of regular users and creators)
- Categories and tags
- Sample products with reviews
- Generated data using Bogus library

## 🎯 Features in Detail

### For Buyers
- Browse and search products by category and tags
- View product details, reviews, and ratings
- Add products to cart and wishlist
- Complete purchases with secure checkout
- Access purchased licenses and downloads
- Write reviews and rate products
- Track order history

### For Creators
- Create and manage digital products
- Upload product files and media
- Set pricing and create variants
- Manage product categories and tags
- Generate and manage discount codes
- View product performance analytics
- Create posts to engage with audience
- Process orders and licenses

## 🔒 Security Features
- Password hashing with salt
- Cookie-based authentication with secure settings
- Role-based access control
- SQL injection protection via Entity Framework
- Secure session management

## 📝 Configuration
- Session timeout: 2 hours
- Cookie authentication with secure login/logout paths
- Development environment with detailed error pages
- Production environment with custom error handling

## 🤝 Contributing
This is a prototype MVC application demonstrating modern ASP.NET Core development practices including:
- Clean architecture with repository pattern
- Entity Framework Core migrations
- View model design pattern
- Dependency injection
- Async/await programming

## 📄 License
This project is part of an educational prototype for ITI (Information Technology Institute).

---

<div align="center">

**Built with ❤️ using ASP.NET Core MVC**

</div>
