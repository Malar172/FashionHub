# FashionHub: Design Documentation

FashionHub is an online fashion store built with ASP.NET Core MVC, Entity Framework Core, and Azure SQL. Customers can browse products, choose a size, add items to a shopping bag, place an order, and pay with Stripe in test mode. Admins can manage products.

This document contains the sitemap, wireframe notes, use case diagram, class diagram, ER diagram, architecture, and order flow. GitHub renders the Mermaid diagrams in this Markdown file.

> **Note:** Check that the routes, database entities, integrations, and features shown here match what is actually implemented in your project before presenting this document.

## Contents

1. [Sitemap](#1-sitemap)
2. [Wireframes](#2-wireframes)
3. [Use case diagram](#3-use-case-diagram)
4. [Class diagram](#4-class-diagram)
5. [ER diagram](#5-er-diagram)
6. [Architecture and integrations](#6-architecture-and-integrations)
7. [Order and payment flow](#7-order-and-payment-flow)

---

## 1. Sitemap

```mermaid
flowchart TD
  H[Home] --> NA[New Arrivals]
  H --> P[Products]
  H --> CAT[Categories menu]
  H --> SR[Search results]
  H --> C[Shopping bag]
  H --> LG[Log in / Register]
  H --> PR[Privacy]

  CAT --> D[Dresses]
  CAT --> J[Jackets and Outerwear]
  CAT --> B[Bags]
  CAT --> SH[Shoes]
  CAT --> W[Watches]
  CAT --> AC[Accessories]

  P --> PD[Product details]
  NA --> PD
  PD --> C

  C --> L{Logged in?}
  L -- No --> LG
  LG --> C
  L -- Yes --> PL[Place order]

  PL --> OL[My Orders]
  OL --> OD[Order details]
  OD --> ST[Stripe test checkout]
  ST --> OD

  LG --> OL
  LG --> AM[Admin: Manage Products]
  AM --> CR[Create product]
  AM --> ED[Edit product]
  AM --> DL[Delete product]
```

| Area | Pages | Access |
|---|---|---|
| Public | Home, New Arrivals, Products, category pages, product details, Privacy | Everyone |
| Account | Log in, Register | Everyone |
| Customer | Shopping bag, My Orders, Order details, Stripe checkout | Logged-in users |
| Admin | Manage Products, Create, Edit, Delete | Admin role only |

---

## 2. Wireframes

Add your wireframe images to an `images/` folder in this repository, then update the filenames below to match your images.

```markdown
![Home wireframe](images/wireframe-home.png)
![Product list wireframe](images/wireframe-products.png)
![Product details wireframe](images/wireframe-details.png)
![Shopping bag wireframe](images/wireframe-bag.png)
```

### Layout notes

- **Home:** Navigation bar with logo, Home, New Arrivals, Products, Categories, search, account, and shopping bag; hero banner; category tiles; new arrivals grid.
- **Product list:** Navigation bar, category filter and search, and product cards showing an image, name, price, and a size or add-to-bag option.
- **Product details:** Product image; category, name, brand, price, description, size selector, colour, stock status, quantity, and Add to Bag button.
- **Shopping bag:** Items with image, name, size, quantity, and remove option; order summary and Place Order button.

---

## 3. Use case diagram

```mermaid
flowchart LR
  G([Guest]) --- U1([Browse products])
  G --- U2([Search products])
  G --- U3([View product details])
  G --- U4([Register])
  G --- U5([Log in])

  CU([Customer]) --- U6([Add to bag with size and quantity])
  CU --- U7([View and edit bag])
  CU --- U8([Place order])
  CU --- U9([Pay with Stripe])
  CU --- U10([View my orders])

  AD([Admin]) --- U11([Create, edit and delete products])

  U9 --- ST([Stripe API])
  U1 --- FR([Frankfurter exchange-rate API])

  CU -. is a .-> G
  AD -. is a .-> CU
```

---

## 4. Class diagram

```mermaid
classDiagram
  class ApplicationUser {
    +string Id
    +string Email
  }

  class Category {
    +int Id
    +string CategoryName
  }

  class Product {
    +int Id
    +string ProductName
    +string Brand
    +string Description
    +decimal Price
    +int Stock
    +bool IsNewArrival
    +string ImageUrl
    +string Sizes
    +string Color
    +int CategoryId
  }

  class ShoppingCart {
    +int Id
    +string UserId
    +int ProductId
    +int Quantity
    +string Size
    +bool IsDeleted
  }

  class Order {
    +int Id
    +string UserId
    +DateTime CreateDate
    +int OrderStatusId
    +string StripeCheckoutSessionId
  }

  class OrderDetail {
    +int Id
    +int OrderId
    +int ProductId
    +int Quantity
    +string Size
    +decimal UnitPrice
  }

  class OrderStatus {
    +int Id
    +string StatusName
  }

  Category "1" --> "*" Product
  ApplicationUser "1" --> "*" ShoppingCart
  Product "1" --> "*" ShoppingCart
  ApplicationUser "1" --> "*" Order
  Order "1" --> "*" OrderDetail
  Product "1" --> "*" OrderDetail
  OrderStatus "1" --> "*" Order
```

### Class diagram notes

- Each `ShoppingCart` row represents one shopping-bag line. The same product in a different size is a separate line.
- Removing an item sets `IsDeleted` instead of deleting the row (soft delete).
- `OrderDetail.UnitPrice` stores the product price at the time of the order.
- `Sizes` on `Product` is a comma-separated list, for example `XS,S,M,L,XL`.

---

## 5. ER diagram

```mermaid
erDiagram
  AspNetUsers ||--o{ ShoppingCart : owns
  AspNetUsers ||--o{ Orders : places
  Category ||--o{ Products : contains
  Products ||--o{ ShoppingCart : "added as"
  Orders ||--|{ OrderDetail : includes
  Products ||--o{ OrderDetail : "sold as"
  OrderStatus ||--o{ Orders : describes

  AspNetUsers {
    string Id PK
    string Email
    string PasswordHash
  }

  Category {
    int Id PK
    string CategoryName
  }

  Products {
    int Id PK
    string ProductName
    string Brand
    string Description
    decimal Price
    int Stock
    bool IsNewArrival
    string ImageUrl
    string Sizes
    string Color
    int CategoryId FK
  }

  ShoppingCart {
    int Id PK
    string UserId FK
    int ProductId FK
    int Quantity
    string Size
    bool IsDeleted
  }

  Orders {
    int Id PK
    string UserId FK
    datetime CreateDate
    int OrderStatusId FK
    string StripeCheckoutSessionId
  }

  OrderDetail {
    int Id PK
    int OrderId FK
    int ProductId FK
    int Quantity
    string Size
    decimal UnitPrice
  }

  OrderStatus {
    int Id PK
    string StatusName
  }
```

> Table names in this diagram follow the entity names in the design. Check them against your actual database and adjust if any table has a different name.

---

## 6. Architecture and integrations

```mermaid
flowchart LR
  B[Browser] --> CT[Controllers]
  CT --> V[Razor Views]
  CT --> M[Models]
  CT --> CS[CurrencyService]
  CT --> DB[(Azure SQL via EF Core)]

  CS --> FR[Frankfurter API]
  CT --> ST[Stripe API sandbox]
  ST -. signed webhook .-> CT

  ID[ASP.NET Core Identity] --> DB
  CT --- ID
```

| Layer | Technology |
|---|---|
| Backend | C#, ASP.NET Core MVC |
| Database | Azure SQL, Entity Framework Core, migrations |
| Authentication | ASP.NET Core Identity with the Admin role |
| Frontend | Razor views, Bootstrap, custom CSS and JavaScript |
| Payments | Stripe Checkout in test mode |
| Exchange rates | Frankfurter API through `CurrencyService` |
| Hosting | Azure App Service, Sweden Central |

---

## 7. Order and payment flow

```mermaid
sequenceDiagram
  actor Customer
  participant App as FashionHub (Orders controller)
  participant DB as Azure SQL
  participant Stripe

  Customer->>App: Place order from shopping bag
  App->>DB: Create Order (Pending payment) and OrderDetails
  App->>DB: Mark shopping-bag lines as deleted
  Customer->>App: Start checkout
  App->>Stripe: Create Checkout session
  Stripe-->>Customer: Show hosted payment page
  Customer->>Stripe: Pay with test card
  Stripe-->>App: Send signed webhook (payment confirmed)
  App->>DB: Set order status to Paid
```

The return from Stripe to the order page does not confirm payment. Onl
