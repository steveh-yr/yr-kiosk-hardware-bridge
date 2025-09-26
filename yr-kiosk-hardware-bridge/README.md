# Kiosk Hardware Agent Bridge API

This API allows for sending kiosk orders directly to the hardware agent. It connects to an
MQTT server, and forwards messages is received to the topic:
- `/hardware_order/{agentId:guid}`

HW Agent can then listen to the topic and save the order locally.

## Authorization

The api expects the token srjguhsie74htsdjfga74

The token can be supplied using the header `Authorization: Bearer <token>`
## Endpoints

The API exposes the following endpoints:

### POST `/hardware_order/{agentId}`

#### Example Payload

```json
{
  "OrderId": "USO046-12333",
  "OrderPayload": "<order recipe>"
}
```