# messageriaRabbitMQ

Exemplo prático de mensageria com **RabbitMQ** e **C#/.NET**, com uma aplicação que envia mensagens (producer) e outra que as recebe (consumer).

> Este projeto foi desenvolvido com base no vídeo [Messaging in practice - RabbitMQ and C#](https://www.youtube.com/watch?v=BPdPXtBrds4), do canal [Milton Sampaio - Programação](https://www.youtube.com/channel/UCXpZv9cqYzcv3ioVIEbAtRw).

## Sobre o projeto

Em sistemas distribuídos, nem sempre é bom que um serviço chame outro diretamente e espere a resposta. Com uma fila de mensagens, o remetente publica a mensagem e segue em frente, enquanto o destinatário a consome no seu próprio ritmo. Isso desacopla as aplicações e ajuda a lidar com picos de carga.

Este repositório demonstra esse fluxo de forma simples:

1. O **Producer** envia mensagens para uma fila no RabbitMQ.
2. O RabbitMQ armazena as mensagens na fila até que alguém as consuma.
3. O **Consumer** lê as mensagens da fila e as processa.

## Estrutura do repositório

```
messageriaRabbitMQ/
├── producer/
│   └── Producer/     # Aplicação que publica mensagens na fila
└── consumer/
    └── Consumer/     # Aplicação que consome mensagens da fila
```

## Tecnologias

- C# / .NET
- RabbitMQ
- Docker (para executar o RabbitMQ localmente)

## Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) instalado
- [Docker](https://www.docker.com/) instalado

## Como executar

### 1. Subir o RabbitMQ

```bash
docker run -d --hostname rabbit --name rabbitmq \
  -p 5672:5672 \
  -p 15672:15672 \
  rabbitmq:3-management
```

- Porta `5672`: comunicação com as aplicações.
- Porta `15672`: painel de administração em [http://localhost:15672](http://localhost:15672) (usuário e senha padrão: `guest` / `guest`).

### 2. Executar o Consumer

Em um terminal:

```bash
cd consumer/Consumer
dotnet run
```

### 3. Executar o Producer

Em outro terminal:

```bash
cd producer/Producer
dotnet run
```

Cada mensagem enviada pelo Producer deve aparecer no terminal do Consumer.

## Aprendizado

Com este projeto, pratiquei:

- Conceitos de mensageria e filas
- Publicação e consumo de mensagens com RabbitMQ
- Comunicação desacoplada entre aplicações em C#
- Execução de serviços de apoio com Docker

## Referências

- Vídeo: [Messaging in practice - RabbitMQ and C#](https://www.youtube.com/watch?v=BPdPXtBrds4), por Milton Sampaio
- [Documentação oficial do RabbitMQ](https://www.rabbitmq.com/docs)
