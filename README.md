# 💡 Solution Overview

Following a detailed analysis of this topic of interest — based on multiple sources of information across areas such as **DevSecOps**, **tool integration**, **secure solution architectures**, **monolithic vs. microservices applications**, and **monorepo vs. polyrepo structures** — the **technical and operational requirements** of this project were defined as follows:

- 🧱 **Purpose:**  
  In the context of founding a startup, there arises a need for a **platform that integrates and guides users** toward a **DevSecOps-oriented approach**.

- ⚙️ **Integrated DevSecOps Platform:**  
  The solution aims to integrate **tools, standards, and best practices** from the DevSecOps domain into a single, cohesive system.

- 🔁 **Coverage of All CI/CD Stages:**  
  The platform must include tools that support best practices in every phase of the **software development lifecycle (SDLC)** — from code build and testing to deployment and monitoring.

- 🧩 **Automated Vulnerability Management:**  
  It must provide **automated tools for vulnerability detection and remediation** across all stages of CI/CD.

- 📊 **Operational Efficiency:**  
  The solution integrates utilities for **administration, performance optimization, and efficient resource usage**.

- 🧬 **Microservices-Centric Architecture:**  
  Designed to particularly benefit **microservices-based architectures**, while maintaining compatibility with monolithic applications.

- 🗂️ **Monorepo-Friendly Development Model:**  
  Supports **monorepo structures** where all microservices are managed in a single repository, with individual branches per service.  
  This approach enables unified collaboration and improved visibility — similar to practices adopted by Google.

- 👥 **Multi-User Design:**  
  Supports multiple **user roles** defined within **GitLab Dev** and **GitLab Ops** environments, aligning with CI/CD responsibilities.

- 🧱 **DevSecOps and Platform Engineering Model:**  
  The solution is built following a **DevSecOps model**, with the potential for extension toward **Platform Engineering** practices.

- 🌐 **Provisioning & Automation:**  
  Both the solution and its supporting infrastructure can be **installed and provisioned using Ansible and Terraform**.

- ☁️ **Cloud-Native Implementation:**  
  The platform is deployed in the **Microsoft Azure Cloud**, utilizing a **Free Trial License**, and primarily relies on **open-source or free tools** suitable for small organizations.

- 🤖 **Automated Installation Playbooks:**  
  Dedicated **Ansible playbooks** are used wherever automated installation is possible, ensuring a **semi-automated setup** process overall.

- 🚀 **Focus on CI/CD Pipeline Optimization:**  
  The solution emphasizes the **organization, security, and performance optimization** of the continuous integration and delivery pipeline.

- 🧱 **Everything as Code Philosophy:**  
  The entire solution follows an **“Everything as Code”** principle, allowing full flexibility in configuration and operation through code-based definitions.

---

> 🧠 **In summary:**  
> This solution is a **cloud-based, semi-automated CI/CD platform** designed to demonstrate how **DevSecOps principles** and **open-source tooling** can be integrated into a cohesive system that supports scalable, secure software delivery — from code commit to deployment monitoring and incident response.

---

# 🏗️ Architecture of the Solution

The solution consists of:

- A **management VM** used to orchestrate installation and configuration.
- An **VM** used to host **devsecops** tools.
- Multiple **target environments** (Dev, Test, Prod AKS clusters and Ubuntu VMs).
- Integrated **DevSecOps components** providing source control, analysis, monitoring, and security.

The figures below illustrate a system composed of **three virtual machines** and **three Kubernetes clusters** hosted in the **Microsoft Azure** infrastructure.

The **three virtual machines** are used to install, maintain, and test the capabilities of the CI/CD solution.  
The **three Kubernetes clusters** correspond to the **Development**, **Testing**, and **Production** environments and can be configured based on the type of application being developed.

![Components Architecture](./images/arhitecture.png)

> 🧩 **Figure 1:** The overall architecture showing the components used to automate vulnerability detection in CI/CD main steps.

![System Architecture – Azure VMs and AKS Clusters](./images/azure.png)

> 🧩 **Figure 2:** The overall architecture showing three management VMs and three AKS clusters within Azure.

---

# 🧱 CI/CD Pipeline Installation & Setup

This section describes how to prepare and install the CI/CD solution and supporting DevSecOps tools.

---

## 📘 Overview

This guide explains the configuration and installation process for a complete CI/CD solution designed for continuous integration and delivery of developed applications.  
It includes examples and setups for tools such as **Jira**, **GitLab CI/CD**, **SonarQube**, **Dependency-Check**, **Argo CD**, **Fluentd**, **Splunk**, **Falco Runtime Security**, **Trivy**, **Nuclei**, **Prometheus**, **Grafana**, and **DataDog**.

> ⚠️ **Important**
>
> - The architecture is designed for **Azure Free Tier** environments with limited CPU and memory resources.
> - This demo **is not production-ready** but follows standard practices for build, test, monitoring, and maintenance processes.
> - It allows users with limited hardware to reproduce and understand the CI/CD environment.

---

## ⚙️ Required Resources

To follow this demo, you need:

- minimum **Azure account** with a _free subscription_ (≈ 200 USD credit / 1 month).
- **Local workstation** with:
  - Visual Studio Code (VS Code)
  - Internet access
  - Basic knowledge of SSH and command-line usage

---

## 📘 Additional Setup Information

> 🧩 **Note:**  
> This `README.md` provides a summarized guide for installing and configuring the CI/CD solution.
>
> For **complete instructions**, including advanced setup, screenshots, troubleshooting, and detailed integrations, please refer to the full Word guide:
>
> **File:** `setup_en.docx`
>
> The full document contains complete installation workflows, extended DevSecOps configurations of tools and frameworks (GitLab, Gitlab Runners, Jira, Confluence, Splunk, ArgoCD, Trivy, Trufflehog, Syft, Grype, Sonarqube, ArgoCD, Junit, Terraform, Ansible, Falco, Grafana, Datadog, Nuclei, Fluentd, Prometheus, docker, kubernetes), and additional administrative notes.

---
