-- Модуль 3. Полная стоимость заказа покупателя:
-- количество продукции × стоимость материалов с учётом нормы расхода.
USE coffee_shop;

CREATE OR REPLACE VIEW v_product_material_cost AS
SELECT
    p.product_id,
    p.name AS product_name,
    p.price AS sale_price,
    COALESCE(SUM(s.quantity * m.price), 0) AS material_cost
FROM products AS p
LEFT JOIN specifications AS s ON s.product_id = p.product_id
LEFT JOIN materials AS m ON m.material_id = s.material_id
GROUP BY p.product_id, p.name, p.price;

CREATE OR REPLACE VIEW v_order_full_cost AS
SELECT
    o.order_no,
    o.order_date,
    c.name AS customer_name,
    oi.product_id,
    cst.product_name,
    oi.quantity,
    cst.material_cost,
    ROUND(oi.quantity * cst.material_cost, 2) AS line_cost
FROM orders AS o
JOIN customers AS c ON c.customer_id = o.customer_id
JOIN order_items AS oi ON oi.order_id = o.order_id
JOIN v_product_material_cost AS cst ON cst.product_id = oi.product_id;

-- Итог по заказу.
SELECT
    order_no,
    order_date,
    customer_name,
    ROUND(SUM(quantity * material_cost), 2) AS full_order_cost
FROM v_order_full_cost
GROUP BY order_no, order_date, customer_name
ORDER BY order_no;

-- Детализация (для проверки расчёта).
SELECT * FROM v_order_full_cost ORDER BY order_no, product_id;
