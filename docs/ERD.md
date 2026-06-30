# Entity Relationship Diagram

## Overview

The data model supports customers, product catalogue, shopping baskets (with bulk discount line totals), and completed orders (for sales analytics).

## Mermaid ERD

```mermaid
erDiagram
    CUSTOMERS ||--o| BASKETS : "has one active"
    CUSTOMERS ||--o{ ORDERS : places
    BASKETS ||--o{ BASKET_ITEMS : contains
    PRODUCTS ||--o{ BASKET_ITEMS : "referenced by"
    PRODUCTS ||--o{ ORDER_LINES : "sold as"
    ORDERS ||--o{ ORDER_LINES : contains

    CUSTOMERS {
        int Id PK
        string Name
        string Email UK
        datetime CreatedAt
    }

    PRODUCTS {
        int Id PK
        string Name
        string Description
        string Sku UK
        decimal UnitPrice
    }

    BASKETS {
        int Id PK
        int CustomerId FK UK
        datetime UpdatedAt
    }

    BASKET_ITEMS {
        int Id PK
        int BasketId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
        decimal DiscountPercent
        decimal LineTotal
    }

    ORDERS {
        int Id PK
        int CustomerId FK
        datetime OrderDate
    }

    ORDER_LINES {
        int Id PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }
```

## Key design decisions

| Decision | Rationale |
|----------|-----------|
| One basket per customer (`CustomerId` unique on `Baskets`) | Simplifies "get current basket" without session management |
| Denormalised `UnitPrice`, `DiscountPercent`, `LineTotal` on basket items | Snapshot pricing at time of add; avoids recalculation drift |
| Separate `Orders` / `OrderLines` from baskets | Baskets are mutable; orders are immutable sales history for reporting |
| Prices exclude VAT | Per assessment assumption; currency documented as ZAR in README |

## Indexes

- `Customers.Email` — unique lookup
- `Products.Sku` — unique catalogue key
- `Baskets.CustomerId` — unique (one active basket)
- `BasketItems (BasketId, ProductId)` — unique line per product
- `Orders.OrderDate` — supports monthly sales stored procedure
