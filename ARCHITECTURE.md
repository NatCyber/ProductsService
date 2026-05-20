# Products Service Architecture

## Microservices Event-Driven Architecture

```
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                              API Gateway / Load Balancer                            │
│                                    (Ocelot / Kong)                                  │
└─────────────────────────────────────────────────────────────────────────────────────┘
                                            │
                    ┌───────────────────────┼───────────────────────┐
                    │                       │                       │
                    ▼                       ▼                       ▼
        ┌───────────────────┐    ┌───────────────────┐    ┌───────────────────┐
        │   Products API    │    │   Orders API      │    │  Payments API     │
        │   :5000           │    │   :5001           │    │   :5002           │
        └───────────────────┘    └───────────────────┘    └───────────────────┘
                    │                       │                       │
                    │                       │                       │
                    ▼                       ▼                       ▼
        ┌───────────────────┐    ┌───────────────────┐    ┌───────────────────┐
        │  PostgreSQL       │    │   PostgreSQL      │    │   PostgreSQL      │
        │  (Products DB)    │    │   (Orders DB)     │    │   (Payments DB)   │
        └───────────────────┘    └───────────────────┘    └───────────────────┘
                    │                       │                       │
                    └───────────────────────┼───────────────────────┘
                                            │
                                            ▼
                        ┌──────────────────────────────────┐
                        │        Message Broker              │
                        │       (RabbitMQ / Kafka)           │
                        └──────────────────────────────────┘
                                            │
                    ┌───────────────────────┼───────────────────────┐
                    ▼                       ▼                       ▼
        ┌───────────────────┐    ┌───────────────────┐    ┌───────────────────┐
        │  Notification     │    │  Inventory        │    │  Analytics        │
        │  Service          │    │  Service          │    │  Service          │
        └───────────────────┘    └───────────────────┘    └───────────────────┘
                                            │                       │
                                ┌───────────┴──────────┐           │
                                ▼                        ▼           ▼
                    ┌───────────────────┐    ┌───────────────────┐ │
                    │   Redis Cache     │    │   MongoDB         │ │
                    │   (Stock Levels)  │    │   (Logs/Events)   │ │
                    └───────────────────┘    └───────────────────┘ │
                                                                   ▼
                                                      ┌───────────────────┐
                                                      │     ELK Stack     │
                                                      │  (Elasticsearch)  │
                                                      └───────────────────┘

┌─────────────────────────────────────────────────────────────────────────────────────┐
│                              React Frontend (Vite)                                  │
│                                    :3000                                            │
│  ┌─────────────────────────────────────────────────────────────────────────────┐   │
│  │  Dashboard Components:                                                      │   │
│  │  • Product Catalog (List/Colour Filter)                                     │   │
│  │  • Product Creation Form                                                    │   │
│  │  • Authentication (JWT Login)                                               │   │
│  └─────────────────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────────────────┘
```

## Event Flow Examples

### Order Creation Flow
```
User → Orders API → Publish OrderCreated Event → RabbitMQ
     → Payments API (consumes event) → Process Payment → Publish PaymentProcessed
     → Inventory Service (consumes event) → Update Stock
```

### Product Creation Flow
```
Admin → Products API → Save to DB → Publish ProductCreated Event → RabbitMQ
      → Search Service (consumes event) → Update Elasticsearch Index
```

## Technologies

- **Backend**: .NET 8 Web API
- **Database**: PostgreSQL with Entity Framework Core
- **Messaging**: RabbitMQ (or Azure Service Bus / Amazon SQS)
- **Frontend**: React + Vite + TypeScript + Tailwind CSS
- **Authentication**: JWT Bearer Tokens
- **Health Checks**: ASP.NET Core Health Checks
- **Containerization**: Docker
- **Reverse Proxy**: Nginx (in production)