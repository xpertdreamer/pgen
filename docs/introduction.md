# Introduction

pgen is a tiny template-manager with a simple workflow:

1. Create a persistent JSON-template.
2. Register it in the application storage.
3. Apply it from anywhere.

To achieve this, the application uses local binary storage in the user's directory.

## Problem and solution

Developers sometimes need to reuse the same directory structures and configuration files across multiple projects.
Creating this files manually every time can be time-consuming.

**pgen** simplifies this process by allowing developers to create, register and apply reusable templates without manually recreting structure.
