\# Moonlit Chapter — Online Bookstore (ASP.NET Core MVC)



Moonlit Chapter is a full-stack e-commerce web application built with \*\*ASP.NET Core 10 MVC\*\*, \*\*Entity Framework Core\*\*, \*\*ASP.NET Core Identity\*\*, and \*\*SQL Server\*\*.



\## Features Implemented

\- \*\*Catalog \& Browsing:\*\* Browse All Books, English Novels, Urdu Novels, and Featured Writers with search, category filter, and price sorting.

\- \*\*Authentication \& Role Management:\*\* Customer registration, login, saved delivery addresses, and role-based access (`Admin` and `Customer`).

\- \*\*Shopping Cart \& Checkout:\*\* Persistent database cart with stock validation and \*\*Cash on Delivery (COD)\*\* order placement.

\- \*\*Order Tracking \& Reviews:\*\* Customers can view order history, cancel pending orders, and submit ratings/reviews.

\- \*\*Admin Dashboard:\*\* Add/edit/delete books with cover image upload, manage writers and categories, update order/payment statuses, and view revenue \& low-stock reports.

\- \*\*DevOps Ready:\*\* Includes `Dockerfile`, `docker-compose.yml` (App + SQL Server), and GitHub Actions CI build workflow.



\## Default Admin Credentials

\- \*\*Email:\*\* `admin@moonlitchapter.com`

\- \*\*Password:\*\* `Admin123`



\## Running Locally

1\. Open `MoonlitChapter.slnx` in Visual Studio 2022/2026.

2\. Run `Update-Database` in Package Manager Console.

3\. Press `F5` to launch the application.



\## Running with Docker

```bash

docker-compose up --build

```



