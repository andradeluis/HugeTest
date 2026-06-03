# Pre-Arrival Check-In API

Build a clean, consumer-friendly **Pre-Arrival Check-In API** for a hotel.

This service sits in front of a legacy PMS and must expose a public contract for three client surfaces:

- mobile app
- web booking flow
- front-desk kiosk

## What to implement

Design and implement endpoints that let a guest:

1. fetch pre-arrival status
2. read their pre-arrival profile
3. update their pre-arrival profile
4. mark themselves ready for arrival

The API should keep all upstream PMS shapes isolated behind an anti-corruption boundary. The legacy system uses concepts and names such as:

- `FolioId`
- `GuestProfile`
- `PreArrivalFlags`
- `AuthorizationVoucher`
- `LinkedFolioOccupants`

These names and structures must **not** leak into the public API.

## Expectations

Focus on:

- API design judgment
- boundary design
- validation
- error handling
- thoughtful tradeoff communication
- practical .NET 8 / ASP.NET Core implementation choices

## Deliverables

Implement the feature module and tests provided in the repository:

- public API surface
- request/response DTOs
- endpoint mappings
- validation hooks
- legacy PMS abstraction boundary
- unit tests for validation and business rules
- integration tests for HTTP contract behavior

## Reviewer focus

We will review for:

- clear, consumer-friendly route and payload design
- separation between public contract and legacy model
- correctness of status/profile/ready transitions
- robust validation and error mapping
- test quality and coverage of edge cases
- clarity and maintainability of the code

## Constraints

- Use the existing ASP.NET Core starter as the host.
- Keep the API cohesive and opinionated.
- Prefer explicit contracts over leaking upstream terminology.
- Make the public API understandable without PMS knowledge.

## Notes

You are free to make reasonable assumptions where the brief is ambiguous. If you do, encode them consistently in the API and tests.