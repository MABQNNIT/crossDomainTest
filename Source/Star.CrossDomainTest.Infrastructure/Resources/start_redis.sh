# Start Redis
redis-server /usr/local/etc/redis/redis.conf --appendonly yes --bind 0.0.0.0 &

# Keep the container running
wait
