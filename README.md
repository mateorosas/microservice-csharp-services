# template-api-rest-net-core

[![forthebadge made-with-dotnet](https://img.shields.io/badge/made_with-.NET_Core-512BD4?labelColor=fff&style=for-the-badge&logo=dot-net)](https://dotnet.microsoft.com/)
[![forthebadge uses-postgresql](https://img.shields.io/badge/uses-PostgreSQL-336791?labelColor=fff&style=for-the-badge&logo=postgresql&logoColor=336791)](https://www.postgresql.org/)
[![forthebadge uses-oracle](https://img.shields.io/badge/uses-Oracle-F80000?labelColor=fff&style=for-the-badge&logo=oracle&logoColor=F80000)](https://www.oracle.com/database/)
[![forthebadge uses-sql-server](https://img.shields.io/badge/uses-SQL_Server-CC2927?labelColor=fff&style=for-the-badge&logo=microsoft-sql-server)](https://www.microsoft.com/en-us/sql-server/)
[![forthebadge uses-docker](https://img.shields.io/badge/uses-docker-2496ED?labelColor=fff&style=for-the-badge&logo=docker&logoColor=2496ED)](https://www.docker.com/)


Merchant onboarding application web portal

- **Project Status:** In early development.

## Table of Contents

- [Overview](#overview)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Version SDK](#version-sdk)
- [First Running](#first-running)
  - [Navigate within the project directory](#navigate-within-the-project-directory)
  - [Install the dependencies](#install-the-dependencies)
  - [Start the server](#start-the-server)
  - [Running with Docker](#running-with-docker)
  

## Overview

This is a template for creating a backend Gateway using .NET Core and various SQL databases. It includes a set of pre-configured tools and libraries to help you get started quickly with best practices and a scalable project structure. The template is designed to be easy to customize and extend for various types of projects.
Template for MVC pattern microservices in ASP.NET Core 8 that exposes the 4 CRUD operations. Contains unit tests.

## Tech Stack

- **Server:** .NET Core
- **Database:** PostgreSQL, Oracle, SQL Server
- **Testing Framework:** xUnit
- **Mocking Framework:** Moq
- **Containerization:** Docker

## Prerequisites

- .NET Core SDK (>= 8.0)
- PostgreSQL
- Oracle Database
- SQL Server
- Docker (>= 20.10.7)
- * Instalar pre-commit:
* Configurar pre-commit en el proyecto:
* Instalar python para poder instalar pre-commit
* Ahora, cada vez que hagan un commit, pre-commit ejecutará los scripts definidos, como run-spotbugs.sh, para verificar el código antes de realizar el commit.
  pre-commit install
  pip install pre-commit

### Version SDK:

* Instalar SDK 8.0+
  * Windows x64: https://download.visualstudio.microsoft.com/download/pr/93961dfb-d1e0-49c8-9230-abcba1ebab5a/811ed1eb63d7652325727720edda26a8/dotnet-sdk-8.0.100-win-x64.exe
  * Linux: https://learn.microsoft.com/es-es/dotnet/core/install/linux?WT.mc_id=dotnet-35129-website

## First Running
### Navigate within the project directory
- cd content
### Install the dependencies
- npm install
### Start the server
- npm start

### Running with Docker
We share the **Dockerfile** and **docker-compose.yml** files at the root of the project, so that they can containerize in local Docker and do tests.

First we build the image:

```bash
docker-compose build
```
When the image is ready, we start it:

```bash
docker-compose up
```
By default the application runs on port '8080'
Configure the port by changing 'services.api.ports' to __docker-compose.yml__.

## Recommendation: SonarQube Implementation

### Benefits of Integrating SonarQube

Integrating SonarQube into IntelliJ or Visual Studio Code provides immediate feedback on code quality, saves time by automating reviews, and improves developer skills through continuous suggestions and best practices.

- **Immediate Feedback:** Receive real-time feedback on code quality, allowing you to quickly identify and correct errors.
- **Time Savings:** Automates code reviews, eliminating the need for manual analysis and allowing developers to focus on functionality.
- **Continuous Improvement:** Provides suggestions and best practices, encouraging learning and application of higher coding standards.

### Steps to Integrate SonarQube into your local environment

1. **Configuration in IntelliJ:**
 - Install the SonarLint plugin from the IntelliJ marketplace.
 - Connect SonarLint to your SonarQube server using the generated token.
 - Configure analysis rules and start receiving feedback in real time.

2. **Settings in Visual Studio Code:**
 - Install the SonarLint extension from the Visual Studio Code marketplace.
 - Connect SonarLint to your SonarQube server using the generated token.
 - Configure analysis rules and start receiving feedback in real time.

 [Download User Guide](link-to-pdf)

<h4 style="text-align: center"> @2024 - CoE de Desarrollo - Telefonica. </h4>