# Nexho Auth - PoC Microservice ASP.NET Core 8 + Cosmos DB

🧪 Proof of Concept (PoC) for the **Nexho Auth** microservice, developed in ASP.NET Core 8, targeting deployment on **Mahou's corporate Kubernetes cluster**, validating integration with Azure Cosmos DB (NoSQL, Provisioned Throughput mode) and API documentation via Swagger UI.

This PoC has been validated locally using **Minikube (Docker Desktop driver)**, simulating as closely as possible the target scenario on Mahou's Kubernetes cluster.

---

## 🛠 Objectives

- Validate technical integration with Azure Cosmos DB (partitioning and throughput).
- Validate containerized deployment in Kubernetes.
- Confirm best practices on configuration (multistage Dockerfile, resource limits, readiness/liveness probes, etc.).
- Validate API exposure and testing through Swagger UI.
- Prepare for future deployment via **GitOps + ArgoCD** in Mahou's corporate AKS.

---

## 🧰 Technologies used

- .NET 8 (ASP.NET Core Web API)
- Azure Cosmos DB (NoSQL, Provisioned Throughput). Ideally we should have used "serverless" but due to limitations in Azure account, it was decided to use "Provisioned Throughput"
- Docker (multistage build)
- Kubernetes (target: Mahou AKS)
- Minikube (local PoC environment)
- Swagger UI
- GitHub

---

## ⚙ Requirements for deployment in Mahou AKS

- Update connection string to the corresponding one in Mahou azure environment
- Docker images published in the corporate Azure Container Registry (ACR).
- Deployment via Helm Charts managed through GitOps (ArgoCD).
- Secure configuration of sensitive environment variables (e.g., connection strings) via Azure KeyVault or Mahou's Secrets Management.
- Usage of resource limits, probes, and standard observability practices.
- Internal security review before promoting to Pre and Prod environments.

