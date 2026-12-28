CREATE TABLE products (id int PRIMARY KEY, name text NOT NULL, price numeric(10, 2) NOT NULL);
CREATE TABLE orders (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, product_id int NOT NULL, quantity int NOT NULL);

INSERT INTO products
SELECT n, 'Товар ' || n, (random() * 1000)::numeric(10, 2)
FROM generate_series(1, 100) AS n;
