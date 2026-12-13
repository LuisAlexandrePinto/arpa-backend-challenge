-- Cria o utilizador dedicado (ignora se já existir)
SELECT 'CREATE USER arpa_user WITH PASSWORD ''arpa_password'''
WHERE NOT EXISTS (SELECT FROM pg_catalog.pg_roles WHERE rolname = 'arpa_user')\gexec

-- Cria a base de dados com o arpa_user como dono
SELECT 'CREATE DATABASE arpadb OWNER arpa_user'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'arpadb')\gexec

-- Garante permissões totais
GRANT ALL PRIVILEGES ON DATABASE arpadb TO arpa_user;