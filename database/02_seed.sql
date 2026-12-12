-- SMART360 | Step 2: sample data
-- Safe to run again: it clears the tables first and then re-inserts everything.
-- Every login below uses the password:  Smart360@2026
-- (hashed with bcrypt inside the database, so BCrypt.Net in the API can verify it)

truncate table public.follow_up_tasks, public.meetings, public.clients, public.products, public.users
  restart identity cascade;

-- ---------- Users ----------
insert into public.users (id, full_name, email, password_hash, role, zone, department)
select v.id, v.full_name, v.email,
       extensions.crypt('Smart360@2026', extensions.gen_salt('bf', 10)),
       v.role, v.zone, v.department
from (values
  (1, 'Nimal Perera',      'gm@kinlong.demo',        'General Manager',      'All',      'Management'),
  (2, 'Sanduni Fernando',  'manager@kinlong.demo',   'Sales Manager',        'Western',  'Sales'),
  (3, 'Kavindu Silva',     'sales@kinlong.demo',     'Sales Engineer',       'Western',  'Sales'),
  (4, 'Ishara Jayasuriya', 'technical@kinlong.demo', 'Technical Manager',    'Western',  'Technical'),
  (5, 'Dilani Rajapaksa',  'finance@kinlong.demo',   'Finance Manager',      'Western',  'Finance'),
  (6, 'Ruwan Gunasekara',  'hr@kinlong.demo',        'HR Executive',         'Western',  'HR'),
  (7, 'System Admin',      'admin@kinlong.demo',     'System Administrator', 'All',      'IT'),
  (8, 'Tharindu Wickrama', 'south@kinlong.demo',     'Sales Engineer',       'Southern', 'Sales')
) as v(id, full_name, email, role, zone, department);

-- ---------- Clients ----------
insert into public.clients (id, name, sector, city, zone, status, contact_name, notes, owner_id, created_at) values
  (1, 'Colombo Skyline Residences', 'Developer',         'Colombo', 'Western',  'Active',   'Mr. Anura Dias',      'Design stage, high-rise tower',         3, now() - interval '20 days'),
  (2, 'Lanka Glass Systems',        'Facade Contractor', 'Colombo', 'Western',  'Active',   'Ms. Hiruni Perera',   'Hardware selection in progress',        3, now() - interval '25 days'),
  (3, 'Harbour City Properties',    'Developer',         'Colombo', 'Western',  'Active',   'Mr. Rizwan Hameed',   'Interested in smart entrance systems',  3, now() - interval '9 days'),
  (4, 'Negombo Hotels Group',       'Hospitality',       'Negombo', 'Western',  'Prospect', 'Ms. Chathuri Mendis', 'Boutique hotel refurbishment',         2, now() - interval '6 days'),
  (5, 'Southern Transport Project', 'Infrastructure',    'Galle',   'Southern', 'Active',   'Eng. Priyantha Rao',  'Transport infrastructure components',   8, now() - interval '12 days'),
  (6, 'Matara Coastal Builders',    'Contractor',        'Matara',  'Southern', 'Prospect', 'Mr. Sameera Lal',     'Anchor bolts for coastal works',        8, now() - interval '30 days'),
  (7, 'Central Facade Solutions',   'Fabricator',        'Kandy',   'Central',  'Prospect', 'Ms. Nadeesha Karu',   'Looking for cracked-concrete anchors',  1, now() - interval '17 days'),
  (8, 'Kandy Heritage Lofts',       'Developer',         'Kandy',   'Central',  'Inactive', 'Mr. Dhanushka Bandara','On hold until next financial year',     1, now() - interval '60 days');

-- ---------- Meetings (spread over six months so the trend chart has some shape) ----------
insert into public.meetings (id, title, client_id, owner_id, scheduled_at, location, meeting_type, notes, status) values
  ( 1, 'Facade hardware specification review', 1, 3, now() - interval '2 days',   'Client office',     'Review',       'Discussed floor hinges and roller selections. Send updated quotation before Friday.', 'Completed'),
  ( 2, 'Site visit - glass entry systems',     2, 3, now() - interval '5 days',   'Project site',      'Site Visit',   'Client asked for concealed door closer details and a hardware schedule.',             'Completed'),
  ( 3, 'Smart entrance product introduction',  3, 3, now() - interval '9 days',   'Harbour City HQ',   'Presentation', 'Share smart lock information and confirm sample availability.',                        'Completed'),
  ( 4, 'Bridge components discussion',         5, 8, now() - interval '8 days',   'Galle site office', 'Site Visit',   'Introduce road and transport product categories. Arrange technical review.',          'Completed'),
  ( 5, 'Anchor bolt application briefing',     7, 1, now() - interval '12 days',  'Video call',        'Online',       'Client needs cracked-concrete anchor documents and design load clarification.',       'Completed'),
  ( 6, 'Hotel refurbishment kickoff',          4, 2, now() - interval '34 days',  'Negombo',           'Site Visit',   'Walk-through of lobby and guest-room door hardware.',                                  'Completed'),
  ( 7, 'Coastal works anchor discussion',      6, 8, now() - interval '41 days',  'Matara',            'Site Visit',   'Corrosion-resistant fixings requested.',                                               'Completed'),
  ( 8, 'Quarterly account review',             1, 2, now() - interval '55 days',  'Head office',       'Review',       'Reviewed delivery schedule and open issues.',                                          'Completed'),
  ( 9, 'Sample approval meeting',              2, 3, now() - interval '70 days',  'Client office',     'Review',       'Samples approved with minor finish change.',                                           'Completed'),
  (10, 'Introduction call',                    8, 1, now() - interval '95 days',  'Video call',        'Online',       'First conversation about heritage-style hardware.',                                    'Completed'),
  (11, 'Product training session',             3, 4, now() - interval '120 days', 'Harbour City HQ',   'Training',     'Technical training for the client site team.',                                         'Completed'),
  (12, 'Tender clarification',                 5, 8, now() - interval '150 days', 'Galle',             'Review',       'Clarified tender scope and delivery terms.',                                           'Completed'),
  (13, 'Smart lock demo',                      4, 2, now() + interval '3 days',   'Negombo',           'Presentation', 'Live demo of smart lock range.',                                                       'Scheduled'),
  (14, 'Technical review - transport project',5, 4, now() + interval '6 days',   'Galle site office', 'Review',       'Detailed technical review with the client engineers.',                                 'Scheduled');

-- ---------- Follow-up tasks ----------
insert into public.follow_up_tasks (id, title, description, meeting_id, client_id, assignee_id, created_by_id, priority, status, due_at, completed_at) values
  ( 1, 'Send updated facade hardware quotation',     'Quotation to include revised hinge quantities.',      1, 1, 3, 2, 'High',   'In Progress', now() + interval '2 days',   null),
  ( 2, 'Confirm door closer installation detail',    'Check concealed closer detail with technical team.',  2, 2, 4, 3, 'High',   'Open',        now() - interval '1 day',    null),
  ( 3, 'Arrange transport project technical review', 'Book engineers for the Galle site review.',           4, 5, 4, 1, 'Medium', 'Open',        now() + interval '5 days',   null),
  ( 4, 'Share cracked-concrete anchor documents',    'Send test reports and load tables.',                  5, 7, 4, 1, 'High',   'Blocked',     now() - interval '4 days',   null),
  ( 5, 'Prepare smart lock sample proposal',         'Proposal with sample list and pricing.',              3, 3, 3, 3, 'Low',    'Completed',   now() - interval '2 days',   now() - interval '1 day'),
  ( 6, 'Review roller load clarification',           'Confirm sash weight limits.',                         1, 1, 4, 2, 'Medium', 'Open',        now() + interval '7 days',   null),
  ( 7, 'Prepare hotel door hardware schedule',       'Schedule for lobby and guest-room doors.',            6, 4, 3, 2, 'Medium', 'In Progress', now() + interval '4 days',   null),
  ( 8, 'Send corrosion-resistant fixings datasheet', 'Datasheet for coastal conditions.',                   7, 6, 8, 8, 'High',   'Open',        now() + interval '1 day',    null),
  ( 9, 'Update delivery schedule',                   'Share revised schedule after account review.',        8, 1, 2, 2, 'Low',    'Completed',   now() - interval '40 days',  now() - interval '42 days'),
  (10, 'Finish sample finish change',                'Apply finish change approved in sample meeting.',     9, 2, 4, 3, 'Medium', 'Completed',   now() - interval '60 days',  now() - interval '62 days'),
  (11, 'Book training room for site team',           'Reserve room at Harbour City HQ.',                   11, 3, 3, 4, 'Low',    'Completed',   now() - interval '110 days', now() - interval '112 days'),
  (12, 'Prepare tender price comparison',            'Compare three supplier options.',                    12, 5, 8, 1, 'High',   'Blocked',     now() - interval '3 days',   null);

-- ---------- Products (demo placeholders: confirm against the approved catalogue) ----------
insert into public.products (id, name, code, category, description, source, is_verified) values
  (1, 'Door closers',        'DEMO-DC', 'Door Control',      'Category-level demo entry. Confirm full details in the approved door control catalogue.', 'Demo placeholder', false),
  (2, 'Anchor bolts',        'DEMO-AN', 'Anchorage Systems', 'No load rating or cracked-concrete approval is verified in this demo.',                    'Demo placeholder', false),
  (3, 'Glass door hardware', 'DEMO-GD', 'Interior Hardware', 'Confirm official fittings selection and installation instructions.',                       'Demo placeholder', false),
  (4, 'Roller systems',      'DEMO-RL', 'Door & Window',     'Confirm sash weight, roller cycles and opening force.',                                    'Demo placeholder', false),
  (5, 'Smart locks',         'DEMO-SL', 'Access Control',    'Check compatibility, power and locking specification.',                                    'Demo placeholder', false),
  (6, 'Floor hinges',        'DEMO-FH', 'Door Control',      'Confirm door weight limits and finish options.',                                           'Demo placeholder', false);

-- Move the id counters past the ids we inserted by hand
select setval(pg_get_serial_sequence('public.users','id'),           (select max(id) from public.users));
select setval(pg_get_serial_sequence('public.clients','id'),         (select max(id) from public.clients));
select setval(pg_get_serial_sequence('public.meetings','id'),        (select max(id) from public.meetings));
select setval(pg_get_serial_sequence('public.follow_up_tasks','id'), (select max(id) from public.follow_up_tasks));
select setval(pg_get_serial_sequence('public.products','id'),        (select max(id) from public.products));
