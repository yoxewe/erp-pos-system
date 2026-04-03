from main import Database

db = Database()
print('Database created successfully!')
tables = db.fetch_all("SELECT name FROM sqlite_master WHERE type='table'")
print('Tables:', [t[0] for t in tables])
print('\nDefault data:')
print('- Users:', len(db.fetch_all("SELECT * FROM users")))
print('- Currencies:', len(db.fetch_all("SELECT * FROM currencies")))
print('- Units:', len(db.fetch_all("SELECT * FROM units")))
print('- Payment Methods:', len(db.fetch_all("SELECT * FROM payment_methods")))
db.close()
