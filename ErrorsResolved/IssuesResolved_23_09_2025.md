# Kafka Project Issues Log

## Issue 1: Kafka Multi-Broker Timeout

**Date:** 2025-09-23
**Story:** Story 2 – Multi-Broker Kafka + ZooKeeper + Kafka UI
**Environment:** Docker Compose, 3 Kafka brokers, ZooKeeper, Kafka UI

### Issue Description

When trying to create a topic on a 3-broker Kafka cluster, the following error occurred:

```
kafka-topics --create --topic orders --bootstrap-server localhost:9093 --partitions 3 --replication-factor 2
Error while executing topic command : Timed out waiting for a node assignment. Call: createTopics
[2025-09-23 17:09:36,311] ERROR org.apache.kafka.common.errors.TimeoutException: Timed out waiting for a node assignment.
```

**Impact:**

* Could not create topics.
* Cluster unusable for testing until resolved.

### Root Cause

1. Incorrect advertised listeners in Docker Compose configuration.

   * Brokers were advertising `localhost`, which is not reachable by other brokers inside Docker network.
2. Multi-broker communication failure prevented partition/replica assignment.

### Resolution

1. Updated `docker-compose.yml` with correct internal hostnames:

```yaml
KAFKA_ADVERTISED_LISTENERS: PLAINTEXT://kafka1:9092
KAFKA_ADVERTISED_LISTENERS: PLAINTEXT://kafka2:9093
KAFKA_ADVERTISED_LISTENERS: PLAINTEXT://kafka3:9094
```

2. Ensured unique `KAFKA_BROKER_ID` for each broker.
3. Restarted cluster with fresh volumes:

```bash
docker-compose down -v
docker-compose up -d
```

4. Verified cluster health via Kafka UI and CLI.
5. Created topic successfully:

```bash
docker exec -it kafka1 kafka-topics --create --topic orders --bootstrap-server kafka1:9092 --partitions 3 --replication-factor 2
```

### Lessons Learned

* In Docker, internal hostnames must be used for multi-broker Kafka setup.
* Always check advertised listeners and broker IDs when replication fails.
* Kafka UI is very helpful to verify cluster status and troubleshoot broker connectivity.
* Removing persistent volumes helps when brokers fail to see each other due to stale metadata.
