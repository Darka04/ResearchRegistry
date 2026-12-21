-- Необязательные демо-данные. Выполнять после init.sql.

INSERT INTO authors (full_name, affiliation, orcid) VALUES
    ('Анна Смирнова',  'КазНУ им. аль-Фараби', '0000-0002-1825-0097'),
    ('Дмитрий Ким',    'Назарбаев Университет', NULL),
    ('Мария Иванова',  'КБТУ',                  NULL);

INSERT INTO publications (title, abstract, year, doi, journal) VALUES
    ('Основы графов цитирования',        'Обзор методов анализа цитирований.',  2018, '10.1000/rr.2018.001', 'Journal of Scientometrics'),
    ('Метрики научной продуктивности',   'Сравнение h-индекса и аналогов.',     2020, '10.1000/rr.2020.002', 'Journal of Scientometrics'),
    ('Реестры публикаций в вузах',       'Опыт внедрения институциональных реестров.', 2022, '10.1000/rr.2022.003', 'Open Science Review'),
    ('Автоматизация учёта цитирований',  NULL,                                  2024, '10.1000/rr.2024.004', 'Open Science Review');

INSERT INTO publication_authors (publication_id, author_id) VALUES
    (1, 1), (2, 1), (2, 2), (3, 2), (3, 3), (4, 3);

INSERT INTO citations (citing_publication_id, cited_publication_id) VALUES
    (2, 1), (3, 1), (3, 2), (4, 1), (4, 2), (4, 3);
