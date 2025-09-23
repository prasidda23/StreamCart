# OrderStream – Event-Driven Order Processing with Kafka & .NET

OrderStream is a real-world event-driven microservices project built with **Apache Kafka (with ZooKeeper)** and **.NET 8**.  
It simulates an **e-commerce order processing pipeline**, showcasing how distributed systems handle real-time data streams with reliability, scalability, and observability.

## 🚀 Features
- **Event-Driven Architecture**: Orders are published as Kafka events.  
- **Producers & Consumers in .NET**: Microservices for order creation, persistence, and analytics.  
- **Scalable Processing**: Multiple partitions and consumer groups for parallel consumption.  
- **Resilience**: Dead Letter Queue, retries, and error handling.  
- **Data Persistence**: Orders stored in SQL Server via EF Core.  
- **Observability**: Metrics and monitoring integrated (Prometheus/Grafana).  
- **CI/CD Pipeline**: Automated builds and tests using GitHub Actions.  

## 🏗️ Current Sprint (Sprint 1 – Project Foundation)
- GitHub repository with clean structure.  
- Kafka + ZooKeeper cluster via Docker Compose.  
- .NET application skeleton with health endpoint.  
- GitHub Actions CI pipeline (build & test).  

## 📌 Roadmap
- [ ] Sprint 2: Kafka Producer Service  
- [ ] Sprint 3: Kafka Consumer Service  
- [ ] Sprint 4: Database Persistence  
- [ ] Sprint 5: Analytics Consumer  
- [ ] Sprint 6: Advanced Kafka Features (Partitions, Replication, Schema Registry)  
- [ ] Sprint 7: Error Handling & DLQ  
- [ ] Sprint 8: Observability (Prometheus, Grafana)  
- [ ] Sprint 9: Documentation & Demo  

## 🛠️ Tech Stack
- **Backend**: .NET 8 (C#)  
- **Message Broker**: Apache Kafka + ZooKeeper  
- **Database**: SQL Server (via EF Core)  
- **Containerization**: Docker & Docker Compose  
- **CI/CD**: GitHub Actions  
- **Monitoring**: Prometheus & Grafana  

---

📌 This project demonstrates how event-driven microservices can be built and deployed in real-world systems, making it a great showcase for **Kafka + .NET expertise**.
