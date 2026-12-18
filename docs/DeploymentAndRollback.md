# K-08 - Deployment and Rollback



## 1. Deployment Environment



- Application: Online Pet Adoption Site

- Framework: ASP.NET Core .NET 10

- Packaging: Docker

- CI/CD: GitHub Actions

- Test environment: Temporary Linux runner

- Application port: 8080

- Health endpoint: /health

- Persistent storage: JSON file in a Docker volume



## 2. Versioned Build



GitHub Actions builds and tests the application before

creating a Docker image.



Each image is tagged with the exact Git commit SHA.

The packaged image is uploaded as a downloadable artifact.



## 3. Deployment Instructions



Requirements: Docker and a downloaded release artifact.



Load the image:



```powershell

docker load -i online-pet-adoption.tar.gz

```



Set the image reference to the name and SHA printed by Docker:



```powershell

$image = "online-pet-adoption:REPLACE_WITH_SHA"

```



Create persistent storage and start the application:



```powershell

docker volume create pet-adoption-data

docker run -d --rm --name pet-adoption -p 127.0.0.1:8080:8080 -v pet-adoption-data:/app/App_Data $image

```



Open http://localhost:8080 in a browser.



## 4. Health Check



Visit http://localhost:8080/health.



Expected response: Healthy.



Verify the animal catalog and application workflow.



## 5. Rollback Procedure



1. Identify the previous successful image.

2. Stop the unsuccessful deployment.

3. Load the previous image if it is not already available.

4. Start the previous image using the same persistent volume.

5. Check the health endpoint and existing application records.



Do not delete the data volume during rollback.



For future schema changes, back up the application data

before deployment and verify backward compatibility.

Restore a compatible backup if necessary.



## 6. Rollback Rehearsal



The CI rehearsal uses synthetic application data.



It verifies the previous and current Docker images,

simulates a deployment failure through an incorrect port

configuration, restores the previous image, and verifies

that the stored application remains accessible.



## 7. Evidence



- [K-08 Issue](https://github.com/Erbangurcan/OnlinePetAdoption/issues/9)

- [Pull Request #17](https://github.com/Erbangurcan/OnlinePetAdoption/pull/17)

- [Docker packaging commit](https://github.com/Erbangurcan/OnlinePetAdoption/commit/436110d)

- [Successful packaging and deployment](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50176590184)

- [Rollback commit](https://github.com/Erbangurcan/OnlinePetAdoption/commit/2797d33)

- [Rollback verification](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50178468645)



## 8. Remaining Release Verification



- Independent setup attempt by another team member.

- Peer review and integration into the main branch.

- Final release verification after remaining features are integrated.


