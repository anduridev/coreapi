


ALTER TABLE Common.Countries 
ADD State NVARCHAR(100) NULL



IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States' AND State = 'California')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States', 'American', '+1', 'US', 'USA', 840, NEWID(), 1, 'USD', NULL, NULL, 'California');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States' AND State = 'Texas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States', 'American', '+1', 'US', 'USA', 840, NEWID(), 1, 'USD', NULL, NULL, 'Texas');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United Kingdom' AND State = 'England')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United Kingdom', 'British', '+44', 'GB', 'GBR', 826, NEWID(), 1, 'GBP', NULL, NULL, 'England');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United Kingdom' AND State = 'Scotland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United Kingdom', 'British', '+44', 'GB', 'GBR', 826, NEWID(), 1, 'GBP', NULL, NULL, 'Scotland');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'China' AND State = 'Guangdong')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'China', 'Chinese', '+86', 'CN', 'CHN', 156, NEWID(), 1, 'CNY', NULL, NULL, 'Guangdong');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'China' AND State = 'Shandong')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'China', 'Chinese', '+86', 'CN', 'CHN', 156, NEWID(), 1, 'CNY', NULL, NULL, 'Shandong');
END


IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Brazil' AND State = 'São Paulo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Brazil', 'Brazilian', '+55', 'BR', 'BRA', 76, NEWID(), 1, 'BRL', NULL, NULL, 'São Paulo');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Brazil' AND State = 'Rio de Janeiro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Brazil', 'Brazilian', '+55', 'BR', 'BRA', 76, NEWID(), 1, 'BRL', NULL, NULL, 'Rio de Janeiro');
END


IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Republic of)' AND State = 'Seoul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Republic of)', 'South Korean', '+82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Seoul');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Republic of)' AND State = 'Busan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Republic of)', 'South Korean', '+82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Busan');
END
-- Add more: Incheon, Daegu, Daejeon, Gwangju, Ulsan, Gyeonggi, Gangwon, Chungcheongbuk, Chungcheongnam, Jeollabuk, Jeollanam, Gyeongsangbuk, Gyeongsangnam, Jeju
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Japan' AND State = 'Tokyo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Japan', 'Japanese', '+81', 'JP', 'JPN', 392, NEWID(), 1, 'JPY', NULL, NULL, 'Tokyo');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Japan' AND State = 'Osaka')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Japan', 'Japanese', '+81', 'JP', 'JPN', 392, NEWID(), 1, 'JPY', NULL, NULL, 'Osaka');
END
-- Add more: Hokkaido, Kyoto, Aichi, Fukuoka, Kanagawa, Saitama, Hyogo, Chiba, Hiroshima, Shizuoka, Niigata, Okayama, Miyagi, Nagano
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Philippines' AND State = 'Metro Manila')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Philippines', 'Filipino', '+63', 'PH', 'PHL', 608, NEWID(), 1, 'PHP', NULL, NULL, 'Metro Manila');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Philippines' AND State = 'Cebu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Philippines', 'Filipino', '+63', 'PH', 'PHL', 608, NEWID(), 1, 'PHP', NULL, NULL, 'Cebu');
END
-- Add more: Davao, Bulacan, Cavite, Laguna, Rizal, Pangasinan, Negros Occidental, Batangas, Pampanga, Iloilo, Zamboanga, Bohol, Leyte, Quezon

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mexico' AND State = 'Mexico City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mexico', 'Mexican', '+52', 'MX', 'MEX', 484, NEWID(), 1, 'MXN', NULL, NULL, 'Mexico City');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mexico' AND State = 'Jalisco')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mexico', 'Mexican', '+52', 'MX', 'MEX', 484, NEWID(), 1, 'MXN', NULL, NULL, 'Jalisco');
END
-- Add more: Nuevo León, Veracruz, Puebla, Guanajuato, Baja California, Chihuahua, Michoacán, Guerrero, Tamaulipas, Sinaloa, Coahuila, Sonora, San Luis Potosí, Morelos
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Vietnam' AND State = 'Hanoi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Vietnam', 'Vietnamese', '+84', 'VN', 'VNM', 704, NEWID(), 1, 'VND', NULL, NULL, 'Hanoi');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Vietnam' AND State = 'Ho Chi Minh City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Vietnam', 'Vietnamese', '+84', 'VN', 'VNM', 704, NEWID(), 1, 'VND', NULL, NULL, 'Ho Chi Minh City');
END
-- Add more: Hai Phong, Da Nang, Can Tho, Binh Duong, Dong Nai, Khanh Hoa, Lam Dong, Quang Ninh, Ba Ria-Vung Tau, Thua Thien Hue, Hai Duong, Hung Yen, Bac Ninh, Thanh Hoa

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nigeria' AND State = 'Lagos')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nigeria', 'Nigerian', '+234', 'NG', 'NGA', 566, NEWID(), 1, 'NGN', NULL, NULL, 'Lagos');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nigeria' AND State = 'Kano')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nigeria', 'Nigerian', '+234', 'NG', 'NGA', 566, NEWID(), 1, 'NGN', NULL, NULL, 'Kano');
END
-- Add more: Rivers, Delta, Oyo, Kaduna, Katsina, Edo, Borno, Bauchi, Akwa Ibom, Imo, Niger, Ogun, Sokoto, Ondo, Osun
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Pakistan' AND State = 'Punjab')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Pakistan', 'Pakistani', '+92', 'PK', 'PAK', 586, NEWID(), 1, 'PKR', NULL, NULL, 'Punjab');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Pakistan' AND State = 'Sindh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Pakistan', 'Pakistani', '+92', 'PK', 'PAK', 586, NEWID(), 1, 'PKR', NULL, NULL, 'Sindh');
END
-- Add more: Khyber Pakhtunkhwa, Balochistan, Islamabad, Gilgit-Baltistan, Azad Kashmir, FATA (Federally Administered Tribal Areas)

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bangladesh' AND State = 'Dhaka')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bangladesh', 'Bangladeshi', '+880', 'BD', 'BGD', 50, NEWID(), 1, 'BDT', NULL, NULL, 'Dhaka');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bangladesh' AND State = 'Chittagong')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bangladesh', 'Bangladeshi', '+880', 'BD', 'BGD', 50, NEWID(), 1, 'BDT', NULL, NULL, 'Chittagong');
END
-- Add more: Khulna, Rajshahi, Barisal, Sylhet, Rangpur, Mymensingh, Comilla, Narayanganj, Gazipur, Jessore, Bogra, Dinajpur, Brahmanbaria, Tangail
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Egypt' AND State = 'Cairo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Egypt', 'Egyptian', '+20', 'EG', 'EGY', 818, NEWID(), 1, 'EGP', NULL, NULL, 'Cairo');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Egypt' AND State = 'Alexandria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Egypt', 'Egyptian', '+20', 'EG', 'EGY', 818, NEWID(), 1, 'EGP', NULL, NULL, 'Alexandria');
END
-- Add more: Giza, Port Said, Suez, Luxor, Aswan, Ismailia, Damietta, Beheira, Gharbia, Sharqia, Minya, Qena, Sohag, Assiut

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Kenya' AND State = 'Nairobi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Kenya', 'Kenyan', '+254', 'KE', 'KEN', 404, NEWID(), 1, 'KES', NULL, NULL, 'Nairobi');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Kenya' AND State = 'Mombasa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Kenya', 'Kenyan', '+254', 'KE', 'KEN', 404, NEWID(), 1, 'KES', NULL, NULL, 'Mombasa');
END
-- Add more: Kisumu, Nakuru, Eldoret, Machakos, Meru, Kiambu, Nyeri, Kakamega, Kericho, Uasin Gishu, Bungoma, Kisii, Murang'a, Kitui
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Colombia' AND State = 'Bogotá D.C.')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Colombia', 'Colombian', '+57', 'CO', 'COL', 170, NEWID(), 1, 'COP', NULL, NULL, 'Bogotá D.C.');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Colombia' AND State = 'Antioquia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Colombia', 'Colombian', '+57', 'CO', 'COL', 170, NEWID(), 1, 'COP', NULL, NULL, 'Antioquia');
END
-- Add more: Valle del Cauca, Atlántico, Santander, Bolívar, Cundinamarca, Córdoba, Nariño, Boyacá, Magdalena, Norte de Santander, Tolima, Huila, Cauca, Meta
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Peru' AND State = 'Lima')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Peru', 'Peruvian', '+51', 'PE', 'PER', 604, NEWID(), 1, 'PEN', NULL, NULL, 'Lima');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Peru' AND State = 'Arequipa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Peru', 'Peruvian', '+51', 'PE', 'PER', 604, NEWID(), 1, 'PEN', NULL, NULL, 'Arequipa');
END
-- Add more: La Libertad, Piura, Lambayeque, Cusco, Junín, Ica, Ancash, Callao, Loreto, Ucayali, San Martín, Tacna, Ayacucho, Amazonas
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Malaysia' AND State = 'Kuala Lumpur')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Malaysia', 'Malaysian', '+60', 'MY', 'MYS', 458, NEWID(), 1, 'MYR', NULL, NULL, 'Kuala Lumpur');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Malaysia' AND State = 'Selangor')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Malaysia', 'Malaysian', '+60', 'MY', 'MYS', 458, NEWID(), 1, 'MYR', NULL, NULL, 'Selangor');
END
-- Add more: Johor, Sabah, Sarawak, Perak, Penang, Pahang, Negeri Sembilan, Melaka, Kelantan, Terengganu, Kedah, Perlis, Labuan, Putrajaya
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saudi Arabia' AND State = 'Riyadh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saudi Arabia', 'Saudi', '+966', 'SA', 'SAU', 682, NEWID(), 1, 'SAR', NULL, NULL, 'Riyadh');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saudi Arabia' AND State = 'Mecca')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saudi Arabia', 'Saudi', '+966', 'SA', 'SAU', 682, NEWID(), 1, 'SAR', NULL, NULL, 'Mecca');
END
-- Add more: Medina, Eastern Province, Asir, Jizan, Tabuk, Hail, Northern Borders, Qassim, Najran, Al Bahah, Al Jawf
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Thailand' AND State = 'Bangkok')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Thailand', 'Thai', '+66', 'TH', 'THA', 764, NEWID(), 1, 'THB', NULL, NULL, 'Bangkok');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Thailand' AND State = 'Chiang Mai')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Thailand', 'Thai', '+66', 'TH', 'THA', 764, NEWID(), 1, 'THB', NULL, NULL, 'Chiang Mai');
END
-- Add more: Phuket, Surat Thani, Nakhon Ratchasima, Khon Kaen, Udon Thani, Pattaya, Songkhla, Nonthaburi, Chonburi, Samut Prakan, Nakhon Si Thammarat, Lampang, Rayong, Phitsanulok
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Indonesia' AND State = 'Jakarta')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Indonesia', 'Indonesian', '+62', 'ID', 'IDN', 360, NEWID(), 1, 'IDR', NULL, NULL, 'Jakarta');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Indonesia' AND State = 'East Java')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Indonesia', 'Indonesian', '+62', 'ID', 'IDN', 360, NEWID(), 1, 'IDR', NULL, NULL, 'East Java');
END
-- Add more: West Java, Central Java, Banten, Bali, Sumatra, Sulawesi, Kalimantan, West Nusa Tenggara, East Nusa Tenggara, Papua, Maluku, Aceh, North Sumatra, Riau
-- Israel
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Israel' AND State = 'Tel Aviv')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Israel', 'Israeli', '+972', 'IL', 'ISR', 376, NEWID(), 1, 'ILS', NULL, NULL, 'Tel Aviv');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Israel' AND State = 'Jerusalem')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Israel', 'Israeli', '+972', 'IL', 'ISR', 376, NEWID(), 1, 'ILS', NULL, NULL, 'Jerusalem');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Israel' AND State = 'Haifa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Israel', 'Israeli', '+972', 'IL', 'ISR', 376, NEWID(), 1, 'ILS', NULL, NULL, 'Haifa');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Israel' AND State = 'Beersheba')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Israel', 'Israeli', '+972', 'IL', 'ISR', 376, NEWID(), 1, 'ILS', NULL, NULL, 'Beersheba');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Israel' AND State = 'Eilat')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Israel', 'Israeli', '+972', 'IL', 'ISR', 376, NEWID(), 1, 'ILS', NULL, NULL, 'Eilat');
END

-- United Kingdom of Great Britain and Northern Ireland
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United Kingdom of Great Britain and Northern Ireland' AND State = 'England')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United Kingdom of Great Britain and Northern Ireland', 'British', '+44', 'GB', 'GBR', 826, NEWID(), 1, 'GBP', NULL, NULL, 'England');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United Kingdom of Great Britain and Northern Ireland' AND State = 'Scotland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United Kingdom of Great Britain and Northern Ireland', 'British', '+44', 'GB', 'GBR', 826, NEWID(), 1, 'GBP', NULL, NULL, 'Scotland');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United Kingdom of Great Britain and Northern Ireland' AND State = 'Wales')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United Kingdom of Great Britain and Northern Ireland', 'British', '+44', 'GB', 'GBR', 826, NEWID(), 1, 'GBP', NULL, NULL, 'Wales');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United Kingdom of Great Britain and Northern Ireland' AND State = 'Northern Ireland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United Kingdom of Great Britain and Northern Ireland', 'British', '+44', 'GB', 'GBR', 826, NEWID(), 1, 'GBP', NULL, NULL, 'Northern Ireland');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United Kingdom of Great Britain and Northern Ireland' AND State = 'Cornwall')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United Kingdom of Great Britain and Northern Ireland', 'British', '+44', 'GB', 'GBR', 826, NEWID(), 1, 'GBP', NULL, NULL, 'Cornwall');
END

-- Sweden
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sweden' AND State = 'Stockholm')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sweden', 'Swedish', '+46', 'SE', 'SWE', 752, NEWID(), 1, 'SEK', NULL, NULL, 'Stockholm');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sweden' AND State = 'Västra Götaland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sweden', 'Swedish', '+46', 'SE', 'SWE', 752, NEWID(), 1, 'SEK', NULL, NULL, 'Västra Götaland');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sweden' AND State = 'Skåne')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sweden', 'Swedish', '+46', 'SE', 'SWE', 752, NEWID(), 1, 'SEK', NULL, NULL, 'Skåne');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sweden' AND State = 'Uppsala')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sweden', 'Swedish', '+46', 'SE', 'SWE', 752, NEWID(), 1, 'SEK', NULL, NULL, 'Uppsala');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sweden' AND State = 'Östergötland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sweden', 'Swedish', '+46', 'SE', 'SWE', 752, NEWID(), 1, 'SEK', NULL, NULL, 'Östergötland');
END

-- Namibia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Namibia' AND State = 'Khomas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Namibia', 'Namibian', '+264', 'NA', 'NAM', 516, NEWID(), 1, 'NAD', NULL, NULL, 'Khomas');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Namibia' AND State = 'Erongo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Namibia', 'Namibian', '+264', 'NA', 'NAM', 516, NEWID(), 1, 'NAD', NULL, NULL, 'Erongo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Namibia' AND State = 'Oshana')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Namibia', 'Namibian', '+264', 'NA', 'NAM', 516, NEWID(), 1, 'NAD', NULL, NULL, 'Oshana');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Namibia' AND State = 'Oshikoto')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Namibia', 'Namibian', '+264', 'NA', 'NAM', 516, NEWID(), 1, 'NAD', NULL, NULL, 'Oshikoto');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Namibia' AND State = 'Zambezi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Namibia', 'Namibian', '+264', 'NA', 'NAM', 516, NEWID(), 1, 'NAD', NULL, NULL, 'Zambezi');
END

-- Marshall Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Majuro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Majuro');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Kwajalein')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Kwajalein');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Ebeye')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Ebeye');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Arno')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Arno');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Ralik Chain')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Ralik Chain');
END

-- Puerto Rico
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'San Juan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'San Juan');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'Bayamon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'Bayamon');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'Ponce')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'Ponce');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'Caguas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'Caguas');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'Carolina')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'Carolina');
END

-- South Sudan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Central Equatoria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Central Equatoria');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Eastern Equatoria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Eastern Equatoria');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Western Equatoria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Western Equatoria');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Jonglei')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Jonglei');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Upper Nile')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Upper Nile');
END

-- Nicaragua
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'Managua')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'Managua');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'León')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'León');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'Chinandega')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'Chinandega');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'Matagalpa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'Matagalpa');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'Rivas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'Rivas');
END

-- Montserrat
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Saint Peter')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Peter');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Saint Anthony')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Anthony');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Saint George')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Saint George');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Cork Hill')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Cork Hill');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Old Towne')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Old Towne');
END

-- Marshall Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Majuro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Majuro');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Kwajalein')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Kwajalein');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Ebeye')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Ebeye');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Arno')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Arno');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Ralik Chain')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Ralik Chain');
END

-- Puerto Rico
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'San Juan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'San Juan');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'Bayamon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'Bayamon');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'Ponce')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'Ponce');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'Caguas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'Caguas');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Puerto Rico' AND State = 'Carolina')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Puerto Rico', 'Puerto Rican', '+1-787', 'PR', 'PRI', 630, NEWID(), 1, 'USD', NULL, NULL, 'Carolina');
END

-- South Sudan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Central Equatoria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Central Equatoria');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Eastern Equatoria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Eastern Equatoria');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Western Equatoria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Western Equatoria');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Jonglei')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Jonglei');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Sudan' AND State = 'Upper Nile')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Sudan', 'South Sudanese', '+211', 'SS', 'SSD', 728, NEWID(), 1, 'SSP', NULL, NULL, 'Upper Nile');
END

-- Nicaragua
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'Managua')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'Managua');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'León')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'León');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'Chinandega')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'Chinandega');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'Matagalpa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'Matagalpa');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nicaragua' AND State = 'Rivas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nicaragua', 'Nicaraguan', '+505', 'NI', 'NIC', 558, NEWID(), 1, 'NIO', NULL, NULL, 'Rivas');
END

-- Montserrat
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Saint Peter')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Peter');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Saint Anthony')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Anthony');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Saint George')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Saint George');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Cork Hill')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Cork Hill');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montserrat' AND State = 'Old Towne')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montserrat', 'Montserratian', '+1-664', 'MS', 'MSR', 500, NEWID(), 1, 'XCD', NULL, NULL, 'Old Towne');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Hong Kong' AND State = 'Central and Western')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Hong Kong', 'Hong Konger', '+852', 'HK', 'HKG', 344, NEWID(), 1, 'HKD', NULL, NULL, 'Central and Western');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Hong Kong' AND State = 'Eastern')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Hong Kong', 'Hong Konger', '+852', 'HK', 'HKG', 344, NEWID(), 1, 'HKD', NULL, NULL, 'Eastern');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Hong Kong' AND State = 'Southern')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Hong Kong', 'Hong Konger', '+852', 'HK', 'HKG', 344, NEWID(), 1, 'HKD', NULL, NULL, 'Southern');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Hong Kong' AND State = 'Wan Chai')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Hong Kong', 'Hong Konger', '+852', 'HK', 'HKG', 344, NEWID(), 1, 'HKD', NULL, NULL, 'Wan Chai');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Hong Kong' AND State = 'Kowloon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Hong Kong', 'Hong Konger', '+852', 'HK', 'HKG', 344, NEWID(), 1, 'HKD', NULL, NULL, 'Kowloon');
END

-- Falkland Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Falkland Islands' AND State = 'East Falkland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Falkland Islands', 'Falkland Islander', '+500', 'FK', 'FLK', 238, NEWID(), 1, 'FKP', NULL, NULL, 'East Falkland');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Falkland Islands' AND State = 'West Falkland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Falkland Islands', 'Falkland Islander', '+500', 'FK', 'FLK', 238, NEWID(), 1, 'FKP', NULL, NULL, 'West Falkland');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Falkland Islands' AND State = 'West Falkland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Falkland Islands', 'Falkland Islander', '+500', 'FK', 'FLK', 238, NEWID(), 1, 'FKP', NULL, NULL, 'West Falkland');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Falkland Islands' AND State = 'Sea Lion Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Falkland Islands', 'Falkland Islander', '+500', 'FK', 'FLK', 238, NEWID(), 1, 'FKP', NULL, NULL, 'Sea Lion Island');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Falkland Islands' AND State = 'Bleaker Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Falkland Islands', 'Falkland Islander', '+500', 'FK', 'FLK', 238, NEWID(), 1, 'FKP', NULL, NULL, 'Bleaker Island');
END
-- Korea (the Democratic People's Republic of)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Democratic People''s Republic of)' AND State = 'Pyongyang')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Democratic People''s Republic of)', 'North Korean', '+850', 'KP', 'PRK', 408, NEWID(), 1, 'KPW', NULL, NULL, 'Pyongyang');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Democratic People''s Republic of)' AND State = 'Chagang')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Democratic People''s Republic of)', 'North Korean', '+850', 'KP', 'PRK', 408, NEWID(), 1, 'KPW', NULL, NULL, 'Chagang');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Democratic People''s Republic of)' AND State = 'North Hamgyong')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Democratic People''s Republic of)', 'North Korean', '+850', 'KP', 'PRK', 408, NEWID(), 1, 'KPW', NULL, NULL, 'North Hamgyong');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Democratic People''s Republic of)' AND State = 'South Hamgyong')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Democratic People''s Republic of)', 'North Korean', '+850', 'KP', 'PRK', 408, NEWID(), 1, 'KPW', NULL, NULL, 'South Hamgyong');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Democratic People''s Republic of)' AND State = 'Ryanggang')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Democratic People''s Republic of)', 'North Korean', '+850', 'KP', 'PRK', 408, NEWID(), 1, 'KPW', NULL, NULL, 'Ryanggang');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Czech Republic' AND State = 'Prague')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Czech Republic', 'Czech', '+420', 'CZ', 'CZE', 203, NEWID(), 1, 'CZK', NULL, NULL, 'Prague');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Czech Republic' AND State = 'South Moravian')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Czech Republic', 'Czech', '+420', 'CZ', 'CZE', 203, NEWID(), 1, 'CZK', NULL, NULL, 'South Moravian');
END
-- Add more: Moravian-Silesian, Central Bohemian, Plzeň, Liberec, Olomouc, Ústí nad Labem, Hradec Králové, Zlín, Karlovy Vary, Pardubice, Vysočina
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guadeloupe' AND State = 'Basse-Terre')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guadeloupe', 'Guadeloupean', '+590', 'GP', 'GLP', 312, NEWID(), 1, 'EUR', NULL, NULL, 'Basse-Terre');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guadeloupe' AND State = 'Grande-Terre')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guadeloupe', 'Guadeloupean', '+590', 'GP', 'GLP', 312, NEWID(), 1, 'EUR', NULL, NULL, 'Grande-Terre');
END
-- Add more: Marie-Galante, La Désirade, Les Saintes, Saint-Martin (French part), Saint-Barthélemy

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cameroon' AND State = 'Centre')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cameroon', 'Cameroonian', '+237', 'CM', 'CMR', 120, NEWID(), 1, 'XAF', NULL, NULL, 'Centre');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cameroon' AND State = 'Littoral')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cameroon', 'Cameroonian', '+237', 'CM', 'CMR', 120, NEWID(), 1, 'XAF', NULL, NULL, 'Littoral');
END
-- Add more: Northwest, Southwest, West, Adamawa, East, Far North, North, South

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Samoa' AND State = 'Upolu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Samoa', 'Samoan', '+685', 'WS', 'WSM', 882, NEWID(), 1, 'WST', NULL, NULL, 'Upolu');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Samoa' AND State = 'Savai''i')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Samoa', 'Samoan', '+685', 'WS', 'WSM', 882, NEWID(), 1, 'WST', NULL, NULL, 'Savai''i');
END
-- Add more: A'ana, Aiga-i-le-Tai, Atua, Va'a-o-Fonoti, Fa'asaleleaga, Gaga'emauga, Gaga'ifomauga, Palauli, Satupa'itea, Tuamasaga, Vaisigano

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Croatia' AND State = 'Zagreb')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Croatia', 'Croatian', '+385', 'HR', 'HRV', 191, NEWID(), 1, 'HRK', NULL, NULL, 'Zagreb');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Croatia' AND State = 'Split-Dalmatia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Croatia', 'Croatian', '+385', 'HR', 'HRV', 191, NEWID(), 1, 'HRK', NULL, NULL, 'Split-Dalmatia');
END
-- Add more: Primorje-Gorski Kotar, Istria, Osijek-Baranja, Zadar, Šibenik-Knin, Vukovar-Srijem, Dubrovnik-Neretva, Karlovac, Sisak-Moslavina

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Vincent and the Grenadines' AND State = 'Saint George')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Vincent and the Grenadines', 'Vincentian', '+1784', 'VC', 'VCT', 670, NEWID(), 1, 'XCD', NULL, NULL, 'Saint George');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Vincent and the Grenadines' AND State = 'Saint Andrew')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Vincent and the Grenadines', 'Vincentian', '+1784', 'VC', 'VCT', 670, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Andrew');
END
-- Add more: Saint David, Saint Patrick, Grenadines

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Denmark' AND State = 'Capital Region')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Denmark', 'Danish', '+45', 'DK', 'DNK', 208, NEWID(), 1, 'DKK', NULL, NULL, 'Capital Region');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Denmark' AND State = 'Central Jutland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Denmark', 'Danish', '+45', 'DK', 'DNK', 208, NEWID(), 1, 'DKK', NULL, NULL, 'Central Jutland');
END
-- Add more: North Jutland, Zealand, South Denmark, Faroe Islands, Greenland
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cape Verde' AND State = 'Santiago')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cape Verde', 'Cape Verdean', '+238', 'CV', 'CPV', 132, NEWID(), 1, 'CVE', NULL, NULL, 'Santiago');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cape Verde' AND State = 'São Vicente')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cape Verde', 'Cape Verdean', '+238', 'CV', 'CPV', 132, NEWID(), 1, 'CVE', NULL, NULL, 'São Vicente');
END
-- Add more: Santo Antão, Fogo, Maio, Boa Vista, Sal, Brava, Santa Luzia (uninhabited)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Monaco' AND State = 'Monaco-Ville')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Monaco', 'Monegasque', '+377', 'MC', 'MCO', 492, NEWID(), 1, 'EUR', NULL, NULL, 'Monaco-Ville');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Monaco' AND State = 'Monte Carlo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Monaco', 'Monegasque', '+377', 'MC', 'MCO', 492, NEWID(), 1, 'EUR', NULL, NULL, 'Monte Carlo');
END
-- Add more: La Condamine, Fontvieille, Moneghetti, LarvottoIF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bonaire' AND State = 'Kralendijk')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bonaire', 'Bonairean', '+5997', 'BQ', 'BES', 535, NEWID(), 1, 'USD', NULL, NULL, 'Kralendijk');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bonaire' AND State = 'Rincon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bonaire', 'Bonairean', '+5997', 'BQ', 'BES', 535, NEWID(), 1, 'USD', NULL, NULL, 'Rincon');
END
-- Add more: Antriol, Nikiboko, Tera Cora, Noord Salina
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mozambique' AND State = 'Maputo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mozambique', 'Mozambican', '+258', 'MZ', 'MOZ', 508, NEWID(), 1, 'MZN', NULL, NULL, 'Maputo');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mozambique' AND State = 'Gaza')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mozambique', 'Mozambican', '+258', 'MZ', 'MOZ', 508, NEWID(), 1, 'MZN', NULL, NULL, 'Gaza');
END
-- Add more: Inhambane, Sofala, Manica, Zambezia, Nampula, Cabo Delgado, Niassa, Tete

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Algeria' AND State = 'Algiers')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Algeria', 'Algerian', '+213', 'DZ', 'DZA', 12, NEWID(), 1, 'DZD', NULL, NULL, 'Algiers');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Algeria' AND State = 'Oran')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Algeria', 'Algerian', '+213', 'DZ', 'DZA', 12, NEWID(), 1, 'DZD', NULL, NULL, 'Oran');
END
-- Add more: Constantine, Annaba, Blida, Batna, Tizi Ouzou, Setif, Sidi Bel Abbes, Bejaia, Mostaganem

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'British Indian Ocean Territory (the)' AND State = 'Diego Garcia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'British Indian Ocean Territory (the)', 'Chagossian', '+246', 'IO', 'IOT', 86, NEWID(), 1, 'USD', NULL, NULL, 'Diego Garcia');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'British Indian Ocean Territory (the)' AND State = 'Peros Banhos')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'British Indian Ocean Territory (the)', 'Chagossian', '+246', 'IO', 'IOT', 86, NEWID(), 1, 'USD', NULL, NULL, 'Peros Banhos');
END
-- Add more: Salomon Islands, Eagle Islands, Three Brothers, Nelson Island

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'El Salvador' AND State = 'San Salvador')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'El Salvador', 'Salvadoran', '+503', 'SV', 'SLV', 222, NEWID(), 1, 'USD', NULL, NULL, 'San Salvador');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'El Salvador' AND State = 'Santa Ana')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'El Salvador', 'Salvadoran', '+503', 'SV', 'SLV', 222, NEWID(), 1, 'USD', NULL, NULL, 'Santa Ana');
END
-- Add more: San Miguel, La Libertad, Sonsonate, Usulután, La Paz, Chalatenango, Cuscatlán, Ahuachapán

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Grenada' AND State = 'Saint George')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Grenada', 'Grenadian', '+1473', 'GD', 'GRD', 308, NEWID(), 1, 'XCD', NULL, NULL, 'Saint George');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Grenada' AND State = 'Saint Andrew')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Grenada', 'Grenadian', '+1473', 'GD', 'GRD', 308, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Andrew');
END
-- Add more: Saint David, Saint Patrick, Carriacou and Petite Martinique

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ireland' AND State = 'Leinster')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ireland', 'Irish', '+353', 'IE', 'IRL', 372, NEWID(), 1, 'EUR', NULL, NULL, 'Leinster');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ireland' AND State = 'Munster')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ireland', 'Irish', '+353', 'IE', 'IRL', 372, NEWID(), 1, 'EUR', NULL, NULL, 'Munster');
END
-- Add more: Connacht, Ulster (part), Dublin, Cork, Galway, Limerick

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Iraq' AND State = 'Baghdad')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Iraq', 'Iraqi', '+964', 'IQ', 'IRQ', 368, NEWID(), 1, 'IQD', NULL, NULL, 'Baghdad');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Iraq' AND State = 'Basra')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Iraq', 'Iraqi', '+964', 'IQ', 'IRQ', 368, NEWID(), 1, 'IQD', NULL, NULL, 'Basra');
END
-- Add more: Nineveh, Al-Anbar, Kirkuk, Babil, Najaf, Karbala, Diyala, Maysan, Dhi Qar, Wasit, Saladin, Erbil, Sulaymaniyah

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'France' AND State = 'Île-de-France')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'France', 'French', '+33', 'FR', 'FRA', 250, NEWID(), 1, 'EUR', NULL, NULL, 'Île-de-France');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'France' AND State = 'Provence-Alpes-Côte d''Azur')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'France', 'French', '+33', 'FR', 'FRA', 250, NEWID(), 1, 'EUR', NULL, NULL, 'Provence-Alpes-Côte d''Azur');
END
-- Add more: Auvergne-Rhône-Alpes, Nouvelle-Aquitaine, Occitanie, Hauts-de-France, Grand Est, Pays de la Loire, Normandy, Brittany, Centre-Val de Loire, Bourgogne-Franche-Comté, Corsica

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Myanmar' AND State = 'Yangon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Myanmar', 'Burmese', '+95', 'MM', 'MMR', 104, NEWID(), 1, 'MMK', NULL, NULL, 'Yangon');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Myanmar' AND State = 'Mandalay')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Myanmar', 'Burmese', '+95', 'MM', 'MMR', 104, NEWID(), 1, 'MMK', NULL, NULL, 'Mandalay');
END
-- Add more: Sagaing, Tanintharyi, Bago, Magway, Ayeyarwady, Shan, Kachin, Kayin, Kayah, Chin, Mon, Rakhine, Naypyidaw Union Territory

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Syrian Arab Republic (the)' AND State = 'Damascus')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Syrian Arab Republic (the)', 'Syrian', '+963', 'SY', 'SYR', 760, NEWID(), 1, 'SYP', NULL, NULL, 'Damascus');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Syrian Arab Republic (the)' AND State = 'Aleppo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Syrian Arab Republic (the)', 'Syrian', '+963', 'SY', 'SYR', 760, NEWID(), 1, 'SYP', NULL, NULL, 'Aleppo');
END
-- Add more: Homs, Hama, Latakia, Deir ez-Zor, Al-Hasakah, Raqqa, Quneitra, Daraa, Idlib, Rif Dimashq, Tartus, Al-Suwayda

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cambodia' AND State = 'Phnom Penh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cambodia', 'Cambodian', '+855', 'KH', 'KHM', 116, NEWID(), 1, 'KHR', NULL, NULL, 'Phnom Penh');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cambodia' AND State = 'Siem Reap')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cambodia', 'Cambodian', '+855', 'KH', 'KHM', 116, NEWID(), 1, 'KHR', NULL, NULL, 'Siem Reap');
END
-- Add more: Battambang, Preah Sihanouk, Kampong Cham, Kampong Thom, Kandal, Pursat, Takeo, Banteay Meanchey, Kampong Chhnang, Koh Kong, Prey Veng, Svay Rieng

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mauritius' AND State = 'Port Louis')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mauritius', 'Mauritian', '+230', 'MU', 'MUS', 480, NEWID(), 1, 'MUR', NULL, NULL, 'Port Louis');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mauritius' AND State = 'Plaines Wilhems')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mauritius', 'Mauritian', '+230', 'MU', 'MUS', 480, NEWID(), 1, 'MUR', NULL, NULL, 'Plaines Wilhems');
END
-- Add more: Rivière du Rempart, Pamplemousses, Moka, Flacq, Grand Port, Savanne, Rodrigues, Agaléga Islands

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nauru' AND State = 'Yaren')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nauru', 'Nauruan', '+674', 'NR', 'NRU', 520, NEWID(), 1, 'AUD', NULL, NULL, 'Yaren');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bouvet Island' AND State = 'Bouvet Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bouvet Island', 'Norwegian', '+47', 'BV', 'BVT', 74, NEWID(), 1, 'NOK', NULL, NULL, 'Bouvet Island');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'San Marino' AND State = 'San Marino')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'San Marino', 'Sammarinese', '+378', 'SM', 'SMR', 674, NEWID(), 1, 'EUR', NULL, NULL, 'San Marino');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'San Marino' AND State = 'Borgo Maggiore')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'San Marino', 'Sammarinese', '+378', 'SM', 'SMR', 674, NEWID(), 1, 'EUR', NULL, NULL, 'Borgo Maggiore');
END
-- Add more: Serravalle, Domagnano, Fiorentino, Acquaviva, Faetano, Chiesanuova, Montegiardino

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Kitts and Nevis' AND State = 'Saint Kitts')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Kitts and Nevis', 'Kittitian/Nevisian', '+1869', 'KN', 'KNA', 659, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Kitts');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Kitts and Nevis' AND State = 'Nevis')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Kitts and Nevis', 'Kittitian/Nevisian', '+1869', 'KN', 'KNA', 659, NEWID(), 1, 'XCD', NULL, NULL, 'Nevis');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turks and Caicos Islands (the)' AND State = 'Providenciales')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turks and Caicos Islands (the)', 'Turks and Caicos Islander', '+1649', 'TC', 'TCA', 796, NEWID(), 1, 'USD', NULL, NULL, 'Providenciales');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turks and Caicos Islands (the)' AND State = 'Grand Turk')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turks and Caicos Islands (the)', 'Turks and Caicos Islander', '+1649', 'TC', 'TCA', 796, NEWID(), 1, 'USD', NULL, NULL, 'Grand Turk');
END
-- Add more: South Caicos, Middle Caicos, North Caicos, Salt Cay
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Åland Islands' AND State = 'Mariehamn')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Åland Islands', 'Ålandish', '+35818', 'AX', 'ALA', 248, NEWID(), 1, 'EUR', NULL, NULL, 'Mariehamn');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Åland Islands' AND State = 'Jomala')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Åland Islands', 'Ålandish', '+35818', 'AX', 'ALA', 248, NEWID(), 1, 'EUR', NULL, NULL, 'Jomala');
END
-- Add more: Finström, Lemland, Saltvik, Sund, Hammarland, Eckerö, Föglö, Brändö, Kumlinge, Kökar, Sottunga, Vårdö, Geta, Lumparland
-- Venezuela (Bolivarian Republic of)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela (Bolivarian Republic of)' AND State = 'Carabobo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela (Bolivarian Republic of)', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Carabobo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela (Bolivarian Republic of)' AND State = 'Zulia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela (Bolivarian Republic of)', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Zulia');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela (Bolivarian Republic of)' AND State = 'Miranda')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela (Bolivarian Republic of)', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Miranda');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela (Bolivarian Republic of)' AND State = 'Lara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela (Bolivarian Republic of)', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Lara');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela (Bolivarian Republic of)' AND State = 'Táchira')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela (Bolivarian Republic of)', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Táchira');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela (Bolivarian Republic of)' AND State = 'Falcón')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela (Bolivarian Republic of)', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Falcón');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela (Bolivarian Republic of)' AND State = 'Aragua')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela (Bolivarian Republic of)', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Aragua');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela (Bolivarian Republic of)' AND State = 'Anzoátegui')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela (Bolivarian Republic of)', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Anzoátegui');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela (Bolivarian Republic of)' AND State = 'Nueva Esparta')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela (Bolivarian Republic of)', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Nueva Esparta');
END

-- Virgin Islands (U.S.)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Virgin Islands (U.S.)' AND State = 'Saint Thomas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Virgin Islands (U.S.)', 'American', '+1-340', 'VI', 'VIR', 850, NEWID(), 1, 'USD', NULL, NULL, 'Saint Thomas');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Virgin Islands (U.S.)' AND State = 'Saint John')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Virgin Islands (U.S.)', 'American', '+1-340', 'VI', 'VIR', 850, NEWID(), 1, 'USD', NULL, NULL, 'Saint John');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Virgin Islands (U.S.)' AND State = 'Saint Croix')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Virgin Islands (U.S.)', 'American', '+1-340', 'VI', 'VIR', 850, NEWID(), 1, 'USD', NULL, NULL, 'Saint Croix');
END

-- Macau
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Macau' AND State = 'Macau Peninsula')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Macau', 'Macanese', '+853', 'MO', 'MAC', 446, NEWID(), 1, 'MOP', NULL, NULL, 'Macau Peninsula');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Macau' AND State = 'Taipa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Macau', 'Macanese', '+853', 'MO', 'MAC', 446, NEWID(), 1, 'MOP', NULL, NULL, 'Taipa');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Macau' AND State = 'Coloane')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Macau', 'Macanese', '+853', 'MO', 'MAC', 446, NEWID(), 1, 'MOP', NULL, NULL, 'Coloane');
END

-- United States Minor Outlying Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States Minor Outlying Islands' AND State = 'Wake Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States Minor Outlying Islands', 'American', '+1-808', 'UM', 'UMI', 581, NEWID(), 1, 'USD', NULL, NULL, 'Wake Island');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States Minor Outlying Islands' AND State = 'Johnston Atoll')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States Minor Outlying Islands', 'American', '+1-808', 'UM', 'UMI', 581, NEWID(), 1, 'USD', NULL, NULL, 'Johnston Atoll');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States Minor Outlying Islands' AND State = 'Baker Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States Minor Outlying Islands', 'American', '+1-808', 'UM', 'UMI', 581, NEWID(), 1, 'USD', NULL, NULL, 'Baker Island');
END
-- Uruguay
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uruguay' AND State = 'Montevideo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uruguay', 'Uruguayan', '+598', 'UY', 'URY', 858, NEWID(), 1, 'UYU', NULL, NULL, 'Montevideo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uruguay' AND State = 'Canelones')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uruguay', 'Uruguayan', '+598', 'UY', 'URY', 858, NEWID(), 1, 'UYU', NULL, NULL, 'Canelones');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uruguay' AND State = 'Maldonado')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uruguay', 'Uruguayan', '+598', 'UY', 'URY', 858, NEWID(), 1, 'UYU', NULL, NULL, 'Maldonado');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uruguay' AND State = 'Colonia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uruguay', 'Uruguayan', '+598', 'UY', 'URY', 858, NEWID(), 1, 'UYU', NULL, NULL, 'Colonia');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uruguay' AND State = 'San José')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uruguay', 'Uruguayan', '+598', 'UY', 'URY', 858, NEWID(), 1, 'UYU', NULL, NULL, 'San José');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uruguay' AND State = 'Salto')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uruguay', 'Uruguayan', '+598', 'UY', 'URY', 858, NEWID(), 1, 'UYU', NULL, NULL, 'Salto');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uruguay' AND State = 'Tacuarembó')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uruguay', 'Uruguayan', '+598', 'UY', 'URY', 858, NEWID(), 1, 'UYU', NULL, NULL, 'Tacuarembó');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uruguay' AND State = 'Río Negro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uruguay', 'Uruguayan', '+598', 'UY', 'URY', 858, NEWID(), 1, 'UYU', NULL, NULL, 'Río Negro');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uruguay' AND State = 'Lavalleja')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uruguay', 'Uruguayan', '+598', 'UY', 'URY', 858, NEWID(), 1, 'UYU', NULL, NULL, 'Lavalleja');
END

-- Caribbean Netherlands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Caribbean Netherlands' AND State = 'Bonaire')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Caribbean Netherlands', 'Dutch Caribbean', '+599', 'BQ', 'BES', 535, NEWID(), 1, 'USD', NULL, NULL, 'Bonaire');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Caribbean Netherlands' AND State = 'Sint Eustatius')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Caribbean Netherlands', 'Dutch Caribbean', '+599', 'BQ', 'BES', 535, NEWID(), 1, 'USD', NULL, NULL, 'Sint Eustatius');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Caribbean Netherlands' AND State = 'Saba')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Caribbean Netherlands', 'Dutch Caribbean', '+599', 'BQ', 'BES', 535, NEWID(), 1, 'USD', NULL, NULL, 'Saba');
END

-- Norfolk Island
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Norfolk Island' AND State = 'Norfolk Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Norfolk Island', 'Norfolk Islander', '+6723', 'NF', 'NFK', 574, NEWID(), 1, 'AUD', NULL, NULL, 'Norfolk Island');
END

-- Panama
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Panama' AND State = 'Panama')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Panama', 'Panamanian', '+507', 'PA', 'PAN', 591, NEWID(), 1, 'PAB', NULL, NULL, 'Panama');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Panama' AND State = 'Chiriquí')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Panama', 'Panamanian', '+507', 'PA', 'PAN', 591, NEWID(), 1, 'PAB', NULL, NULL, 'Chiriquí');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Panama' AND State = 'Coclé')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Panama', 'Panamanian', '+507', 'PA', 'PAN', 591, NEWID(), 1, 'PAB', NULL, NULL, 'Coclé');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Panama' AND State = 'Colón')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Panama', 'Panamanian', '+507', 'PA', 'PAN', 591, NEWID(), 1, 'PAB', NULL, NULL, 'Colón');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Panama' AND State = 'Veraguas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Panama', 'Panamanian', '+507', 'PA', 'PAN', 591, NEWID(), 1, 'PAB', NULL, NULL, 'Veraguas');
END

-- Niue
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Niue' AND State = 'Niue')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Niue', 'Niuean', '+683', 'NU', 'NIU', 570, NEWID(), 1, 'NZD', NULL, NULL, 'Niue');
END

-- Turkey
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkey' AND State = 'Istanbul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkey', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Istanbul');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkey' AND State = 'Ankara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkey', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Ankara');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkey' AND State = 'Izmir')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkey', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Izmir');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkey' AND State = 'Bursa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkey', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Bursa');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkey' AND State = 'Antalya')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkey', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Antalya');
END
-- American Samoa
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'American Samoa' AND State = 'Tutuila')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'American Samoa', 'American Samoan', '+1-684', 'AS', 'ASM', 16, NEWID(), 1, 'USD', NULL, NULL, 'Tutuila');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'American Samoa' AND State = 'Manua')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'American Samoa', 'American Samoan', '+1-684', 'AS', 'ASM', 16, NEWID(), 1, 'USD', NULL, NULL, 'Manua');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'American Samoa' AND State = 'Aunuʻu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'American Samoa', 'American Samoan', '+1-684', 'AS', 'ASM', 16, NEWID(), 1, 'USD', NULL, NULL, 'Aunuʻu');
END

-- Georgia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Georgia' AND State = 'Tbilisi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Georgia', 'Georgian', '+995', 'GE', 'GEO', 268, NEWID(), 1, 'GEL', NULL, NULL, 'Tbilisi');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Georgia' AND State = 'Batumi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Georgia', 'Georgian', '+995', 'GE', 'GEO', 268, NEWID(), 1, 'GEL', NULL, NULL, 'Batumi');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Georgia' AND State = 'Kutaisi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Georgia', 'Georgian', '+995', 'GE', 'GEO', 268, NEWID(), 1, 'GEL', NULL, NULL, 'Kutaisi');
END

-- Dominican Republic
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Dominican Republic' AND State = 'Santo Domingo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Dominican Republic', 'Dominican', '+1-809', 'DO', 'DOM', 214, NEWID(), 1, 'DOP', NULL, NULL, 'Santo Domingo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Dominican Republic' AND State = 'Santiago')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Dominican Republic', 'Dominican', '+1-809', 'DO', 'DOM', 214, NEWID(), 1, 'DOP', NULL, NULL, 'Santiago');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Dominican Republic' AND State = 'La Romana')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Dominican Republic', 'Dominican', '+1-809', 'DO', 'DOM', 214, NEWID(), 1, 'DOP', NULL, NULL, 'La Romana');
END

-- Netherlands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Netherlands' AND State = 'Amsterdam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Netherlands', 'Dutch', '+31', 'NL', 'NLD', 528, NEWID(), 1, 'EUR', NULL, NULL, 'Amsterdam');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Netherlands' AND State = 'Rotterdam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Netherlands', 'Dutch', '+31', 'NL', 'NLD', 528, NEWID(), 1, 'EUR', NULL, NULL, 'Rotterdam');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Netherlands' AND State = 'The Hague')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Netherlands', 'Dutch', '+31', 'NL', 'NLD', 528, NEWID(), 1, 'EUR', NULL, NULL, 'The Hague');
END

-- Antarctica
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antarctica' AND State = 'Antarctic Peninsula')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antarctica', 'Antarctic', '+672', 'AQ', 'ATA', 10, NEWID(), 1, 'AUD', NULL, NULL, 'Antarctic Peninsula');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antarctica' AND State = 'Ross Sea')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antarctica', 'Antarctic', '+672', 'AQ', 'ATA', 10, NEWID(), 1, 'AUD', NULL, NULL, 'Ross Sea');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antarctica' AND State = 'South Pole')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antarctica', 'Antarctic', '+672', 'AQ', 'ATA', 10, NEWID(), 1, 'AUD', NULL, NULL, 'South Pole');
END

-- Sint Maarten (Dutch part)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sint Maarten (Dutch part)' AND State = 'Philipsburg')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sint Maarten (Dutch part)', 'Sint Maartener', '+1-721', 'SX', 'SXM', 534, NEWID(), 1, 'ANG', NULL, NULL, 'Philipsburg');
END

-- Faroe Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Faroe Islands' AND State = 'Tórshavn')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Faroe Islands', 'Faroese', '+298', 'FO', 'FRO', 234, NEWID(), 1, 'DKK', NULL, NULL, 'Tórshavn');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Faroe Islands' AND State = 'Klaksvík')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Faroe Islands', 'Faroese', '+298', 'FO', 'FRO', 234, NEWID(), 1, 'DKK', NULL, NULL, 'Klaksvík');
END

-- Singapore
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Singapore' AND State = 'Central Region')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Singapore', 'Singaporean', '+65', 'SG', 'SGP', 702, NEWID(), 1, 'SGD', NULL, NULL, 'Central Region');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Singapore' AND State = 'Eastern Region')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Singapore', 'Singaporean', '+65', 'SG', 'SGP', 702, NEWID(), 1, 'SGD', NULL, NULL, 'Eastern Region');
END
-- Albania
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Albania' AND State = 'Tirana')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Albania', 'Albanian', '+355', 'AL', 'ALB', 8, NEWID(), 1, 'ALL', NULL, NULL, 'Tirana');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Albania' AND State = 'Shkodër')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Albania', 'Albanian', '+355', 'AL', 'ALB', 8, NEWID(), 1, 'ALL', NULL, NULL, 'Shkodër');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Albania' AND State = 'Fier')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Albania', 'Albanian', '+355', 'AL', 'ALB', 8, NEWID(), 1, 'ALL', NULL, NULL, 'Fier');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Albania' AND State = 'Vlorë')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Albania', 'Albanian', '+355', 'AL', 'ALB', 8, NEWID(), 1, 'ALL', NULL, NULL, 'Vlorë');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Albania' AND State = 'Elbasan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Albania', 'Albanian', '+355', 'AL', 'ALB', 8, NEWID(), 1, 'ALL', NULL, NULL, 'Elbasan');
END

-- Turkmenistan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkmenistan' AND State = 'Ashgabat')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkmenistan', 'Turkmen', '+993', 'TM', 'TKM', 795, NEWID(), 1, 'TMT', NULL, NULL, 'Ashgabat');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkmenistan' AND State = 'Mary')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkmenistan', 'Turkmen', '+993', 'TM', 'TKM', 795, NEWID(), 1, 'TMT', NULL, NULL, 'Mary');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkmenistan' AND State = 'Daşoguz')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkmenistan', 'Turkmen', '+993', 'TM', 'TKM', 795, NEWID(), 1, 'TMT', NULL, NULL, 'Daşoguz');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkmenistan' AND State = 'Balkan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkmenistan', 'Turkmen', '+993', 'TM', 'TKM', 795, NEWID(), 1, 'TMT', NULL, NULL, 'Balkan');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Turkmenistan' AND State = 'Lebap')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Turkmenistan', 'Turkmen', '+993', 'TM', 'TKM', 795, NEWID(), 1, 'TMT', NULL, NULL, 'Lebap');
END

-- Belgium
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Belgium' AND State = 'Brussels')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Belgium', 'Belgian', '+32', 'BE', 'BEL', 56, NEWID(), 1, 'EUR', NULL, NULL, 'Brussels');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Belgium' AND State = 'Antwerp')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Belgium', 'Belgian', '+32', 'BE', 'BEL', 56, NEWID(), 1, 'EUR', NULL, NULL, 'Antwerp');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Belgium' AND State = 'Ghent')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Belgium', 'Belgian', '+32', 'BE', 'BEL', 56, NEWID(), 1, 'EUR', NULL, NULL, 'Ghent');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Belgium' AND State = 'Bruges')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Belgium', 'Belgian', '+32', 'BE', 'BEL', 56, NEWID(), 1, 'EUR', NULL, NULL, 'Bruges');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Belgium' AND State = 'Liège')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Belgium', 'Belgian', '+32', 'BE', 'BEL', 56, NEWID(), 1, 'EUR', NULL, NULL, 'Liège');
END

-- Romania
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Romania' AND State = 'Bucharest')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Romania', 'Romanian', '+40', 'RO', 'ROU', 642, NEWID(), 1, 'RON', NULL, NULL, 'Bucharest');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Romania' AND State = 'Cluj-Napoca')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Romania', 'Romanian', '+40', 'RO', 'ROU', 642, NEWID(), 1, 'RON', NULL, NULL, 'Cluj-Napoca');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Romania' AND State = 'Timișoara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Romania', 'Romanian', '+40', 'RO', 'ROU', 642, NEWID(), 1, 'RON', NULL, NULL, 'Timișoara');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Romania' AND State = 'Iași')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Romania', 'Romanian', '+40', 'RO', 'ROU', 642, NEWID(), 1, 'RON', NULL, NULL, 'Iași');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Romania' AND State = 'Constanța')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Romania', 'Romanian', '+40', 'RO', 'ROU', 642, NEWID(), 1, 'RON', NULL, NULL, 'Constanța');
END

-- Nepal
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nepal' AND State = 'Kathmandu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nepal', 'Nepali', '+977', 'NP', 'NPL', 124, NEWID(), 1, 'NPR', NULL, NULL, 'Kathmandu');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nepal' AND State = 'Pokhara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nepal', 'Nepali', '+977', 'NP', 'NPL', 124, NEWID(), 1, 'NPR', NULL, NULL, 'Pokhara');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nepal' AND State = 'Lalitpur')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nepal', 'Nepali', '+977', 'NP', 'NPL', 124, NEWID(), 1, 'NPR', NULL, NULL, 'Lalitpur');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nepal' AND State = 'Bhaktapur')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nepal', 'Nepali', '+977', 'NP', 'NPL', 124, NEWID(), 1, 'NPR', NULL, NULL, 'Bhaktapur');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Nepal' AND State = 'Chitwan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Nepal', 'Nepali', '+977', 'NP', 'NPL', 124, NEWID(), 1, 'NPR', NULL, NULL, 'Chitwan');
END
-- North Macedonia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'North Macedonia' AND State = 'Skopje')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'North Macedonia', 'Macedonian', '+389', 'MK', 'MKD', 807, NEWID(), 1, 'MKD', NULL, NULL, 'Skopje');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'North Macedonia' AND State = 'Bitola')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'North Macedonia', 'Macedonian', '+389', 'MK', 'MKD', 807, NEWID(), 1, 'MKD', NULL, NULL, 'Bitola');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'North Macedonia' AND State = 'Prilep')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'North Macedonia', 'Macedonian', '+389', 'MK', 'MKD', 807, NEWID(), 1, 'MKD', NULL, NULL, 'Prilep');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'North Macedonia' AND State = 'Tetovo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'North Macedonia', 'Macedonian', '+389', 'MK', 'MKD', 807, NEWID(), 1, 'MKD', NULL, NULL, 'Tetovo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'North Macedonia' AND State = 'Ohrid')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'North Macedonia', 'Macedonian', '+389', 'MK', 'MKD', 807, NEWID(), 1, 'MKD', NULL, NULL, 'Ohrid');
END

-- Ghana
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ghana' AND State = 'Accra')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ghana', 'Ghanaian', '+233', 'GH', 'GHA', 288, NEWID(), 1, 'GHS', NULL, NULL, 'Accra');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ghana' AND State = 'Kumasi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ghana', 'Ghanaian', '+233', 'GH', 'GHA', 288, NEWID(), 1, 'GHS', NULL, NULL, 'Kumasi');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ghana' AND State = 'Takoradi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ghana', 'Ghanaian', '+233', 'GH', 'GHA', 288, NEWID(), 1, 'GHS', NULL, NULL, 'Takoradi');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ghana' AND State = 'Tamale')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ghana', 'Ghanaian', '+233', 'GH', 'GHA', 288, NEWID(), 1, 'GHS', NULL, NULL, 'Tamale');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ghana' AND State = 'Ashaiman')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ghana', 'Ghanaian', '+233', 'GH', 'GHA', 288, NEWID(), 1, 'GHS', NULL, NULL, 'Ashaiman');
END

-- Saint Helena, Ascension Island, Tristan da Cunha
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Helena, Ascension Island, Tristan da Cunha' AND State = 'Saint Helena')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Helena, Ascension Island, Tristan da Cunha', 'Saint Helenian', '+290', 'SH', 'SHN', 654, NEWID(), 1, 'SHP', NULL, NULL, 'Saint Helena');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Helena, Ascension Island, Tristan da Cunha' AND State = 'Ascension')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Helena, Ascension Island, Tristan da Cunha', 'Ascension Islander', '+247', 'AC', 'ASC', 654, NEWID(), 1, 'SHP', NULL, NULL, 'Ascension');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Helena, Ascension Island, Tristan da Cunha' AND State = 'Tristan da Cunha')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Helena, Ascension Island, Tristan da Cunha', 'Tristan da Cunha Islander', '+290', 'TC', 'TDC', 654, NEWID(), 1, 'SHP', NULL, NULL, 'Tristan da Cunha');
END

-- New Zealand
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'New Zealand' AND State = 'Auckland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'New Zealand', 'Kiwi', '+64', 'NZ', 'NZL', 554, NEWID(), 1, 'NZD', NULL, NULL, 'Auckland');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'New Zealand' AND State = 'Wellington')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'New Zealand', 'Kiwi', '+64', 'NZ', 'NZL', 554, NEWID(), 1, 'NZD', NULL, NULL, 'Wellington');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'New Zealand' AND State = 'Christchurch')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'New Zealand', 'Kiwi', '+64', 'NZ', 'NZL', 554, NEWID(), 1, 'NZD', NULL, NULL, 'Christchurch');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'New Zealand' AND State = 'Hamilton')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'New Zealand', 'Kiwi', '+64', 'NZ', 'NZL', 554, NEWID(), 1, 'NZD', NULL, NULL, 'Hamilton');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'New Zealand' AND State = 'Dunedin')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'New Zealand', 'Kiwi', '+64', 'NZ', 'NZL', 554, NEWID(), 1, 'NZD', NULL, NULL, 'Dunedin');
END

-- Italy
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Italy' AND State = 'Rome')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Italy', 'Italian', '+39', 'IT', 'ITA', 380, NEWID(), 1, 'EUR', NULL, NULL, 'Rome');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Italy' AND State = 'Milan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Italy', 'Italian', '+39', 'IT', 'ITA', 380, NEWID(), 1, 'EUR', NULL, NULL, 'Milan');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Italy' AND State = 'Venice')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Italy', 'Italian', '+39', 'IT', 'ITA', 380, NEWID(), 1, 'EUR', NULL, NULL, 'Venice');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Italy' AND State = 'Florence')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Italy', 'Italian', '+39', 'IT', 'ITA', 380, NEWID(), 1, 'EUR', NULL, NULL, 'Florence');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Italy' AND State = 'Naples')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Italy', 'Italian', '+39', 'IT', 'ITA', 380, NEWID(), 1, 'EUR', NULL, NULL, 'Naples');
END

-- Philippines (the)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Philippines (the)' AND State = 'Manila')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Philippines (the)', 'Filipino', '+63', 'PH', 'PHL', 608, NEWID(), 1, 'PHP', NULL, NULL, 'Manila');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Philippines (the)' AND State = 'Cebu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Philippines (the)', 'Filipino', '+63', 'PH', 'PHL', 608, NEWID(), 1, 'PHP', NULL, NULL, 'Cebu');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Philippines (the)' AND State = 'Davao')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Philippines (the)', 'Filipino', '+63', 'PH', 'PHL', 608, NEWID(), 1, 'PHP', NULL, NULL, 'Davao');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Philippines (the)' AND State = 'Quezon City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Philippines (the)', 'Filipino', '+63', 'PH', 'PHL', 608, NEWID(), 1, 'PHP', NULL, NULL, 'Quezon City');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Philippines (the)' AND State = 'Makati')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Philippines (the)', 'Filipino', '+63', 'PH', 'PHL', 608, NEWID(), 1, 'PHP', NULL, NULL, 'Makati');
END
-- Zambia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Zambia' AND State = 'Lusaka')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Zambia', 'Zambian', '+260', 'ZM', 'ZMB', 894, NEWID(), 1, 'ZMK', NULL, NULL, 'Lusaka');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Zambia' AND State = 'Copperbelt')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Zambia', 'Zambian', '+260', 'ZM', 'ZMB', 894, NEWID(), 1, 'ZMK', NULL, NULL, 'Copperbelt');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Zambia' AND State = 'Eastern')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Zambia', 'Zambian', '+260', 'ZM', 'ZMB', 894, NEWID(), 1, 'ZMK', NULL, NULL, 'Eastern');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Zambia' AND State = 'Southern')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Zambia', 'Zambian', '+260', 'ZM', 'ZMB', 894, NEWID(), 1, 'ZMK', NULL, NULL, 'Southern');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Zambia' AND State = 'Western')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Zambia', 'Zambian', '+260', 'ZM', 'ZMB', 894, NEWID(), 1, 'ZMK', NULL, NULL, 'Western');
END

-- Guernsey
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guernsey' AND State = 'Saint Peter Port')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guernsey', 'Guernsey', '+44', 'GG', 'GGY', 831, NEWID(), 1, 'GGP', NULL, NULL, 'Saint Peter Port');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guernsey' AND State = 'Saint Sampson')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guernsey', 'Guernsey', '+44', 'GG', 'GGY', 831, NEWID(), 1, 'GGP', NULL, NULL, 'Saint Sampson');
END

-- Hungary
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Hungary' AND State = 'Budapest')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Hungary', 'Hungarian', '+36', 'HU', 'HUN', 348, NEWID(), 1, 'HUF', NULL, NULL, 'Budapest');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Hungary' AND State = 'Debrecen')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Hungary', 'Hungarian', '+36', 'HU', 'HUN', 348, NEWID(), 1, 'HUF', NULL, NULL, 'Debrecen');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Hungary' AND State = 'Szeged')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Hungary', 'Hungarian', '+36', 'HU', 'HUN', 348, NEWID(), 1, 'HUF', NULL, NULL, 'Szeged');
END

-- Democratic Republic of the Congo
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Democratic Republic of the Congo' AND State = 'Kinshasa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Democratic Republic of the Congo', 'Congolese', '+243', 'CD', 'COD', 180, NEWID(), 1, 'CDF', NULL, NULL, 'Kinshasa');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Democratic Republic of the Congo' AND State = 'Lubumbashi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Democratic Republic of the Congo', 'Congolese', '+243', 'CD', 'COD', 180, NEWID(), 1, 'CDF', NULL, NULL, 'Lubumbashi');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Democratic Republic of the Congo' AND State = 'Goma')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Democratic Republic of the Congo', 'Congolese', '+243', 'CD', 'COD', 180, NEWID(), 1, 'CDF', NULL, NULL, 'Goma');
END

-- Poland
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Poland' AND State = 'Warsaw')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Poland', 'Polish', '+48', 'PL', 'POL', 616, NEWID(), 1, 'PLN', NULL, NULL, 'Warsaw');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Poland' AND State = 'Kraków')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Poland', 'Polish', '+48', 'PL', 'POL', 616, NEWID(), 1, 'PLN', NULL, NULL, 'Kraków');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Poland' AND State = 'Wrocław')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Poland', 'Polish', '+48', 'PL', 'POL', 616, NEWID(), 1, 'PLN', NULL, NULL, 'Wrocław');
END

-- Bahrain
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bahrain' AND State = 'Manama')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bahrain', 'Bahraini', '+973', 'BH', 'BHR', 48, NEWID(), 1, 'BHD', NULL, NULL, 'Manama');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bahrain' AND State = 'Riffa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bahrain', 'Bahraini', '+973', 'BH', 'BHR', 48, NEWID(), 1, 'BHD', NULL, NULL, 'Riffa');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bahrain' AND State = 'Muharraq')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bahrain', 'Bahraini', '+973', 'BH', 'BHR', 48, NEWID(), 1, 'BHD', NULL, NULL, 'Muharraq');
END

-- Norway
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Norway' AND State = 'Oslo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Norway', 'Norwegian', '+47', 'NO', 'NOR', 578, NEWID(), 1, 'NOK', NULL, NULL, 'Oslo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Norway' AND State = 'Bergen')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Norway', 'Norwegian', '+47', 'NO', 'NOR', 578, NEWID(), 1, 'NOK', NULL, NULL, 'Bergen');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Norway' AND State = 'Stavanger')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Norway', 'Norwegian', '+47', 'NO', 'NOR', 578, NEWID(), 1, 'NOK', NULL, NULL, 'Stavanger');
END

-- Djibouti
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Djibouti' AND State = 'Djibouti City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Djibouti', 'Djiboutian', '+253', 'DJ', 'DJI', 262, NEWID(), 1, 'DJF', NULL, NULL, 'Djibouti City');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Djibouti' AND State = 'Ali Sabieh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Djibouti', 'Djiboutian', '+253', 'DJ', 'DJI', 262, NEWID(), 1, 'DJF', NULL, NULL, 'Ali Sabieh');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Djibouti' AND State = 'Tadjourah')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Djibouti', 'Djiboutian', '+253', 'DJ', 'DJI', 262, NEWID(), 1, 'DJF', NULL, NULL, 'Tadjourah');
END

-- Venezuela
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela' AND State = 'Carabobo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Carabobo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela' AND State = 'Zulia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Zulia');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela' AND State = 'Miranda')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Miranda');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela' AND State = 'Lara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Lara');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Venezuela' AND State = 'Táchira')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Venezuela', 'Venezuelan', '+58', 'VE', 'VEN', 862, NEWID(), 1, 'VES', NULL, NULL, 'Táchira');
END

-- Taiwan (Province of China)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Taiwan (Province of China)' AND State = 'Taipei')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Taiwan (Province of China)', 'Taiwanese', '+886', 'TW', 'TWN', 158, NEWID(), 1, 'TWD', NULL, NULL, 'Taipei');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Taiwan (Province of China)' AND State = 'Kaohsiung')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Taiwan (Province of China)', 'Taiwanese', '+886', 'TW', 'TWN', 158, NEWID(), 1, 'TWD', NULL, NULL, 'Kaohsiung');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Taiwan (Province of China)' AND State = 'Taichung')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Taiwan (Province of China)', 'Taiwanese', '+886', 'TW', 'TWN', 158, NEWID(), 1, 'TWD', NULL, NULL, 'Taichung');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Taiwan (Province of China)' AND State = 'Tainan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Taiwan (Province of China)', 'Taiwanese', '+886', 'TW', 'TWN', 158, NEWID(), 1, 'TWD', NULL, NULL, 'Tainan');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Taiwan (Province of China)' AND State = 'Keelung')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Taiwan (Province of China)', 'Taiwanese', '+886', 'TW', 'TWN', 158, NEWID(), 1, 'TWD', NULL, NULL, 'Keelung');
END

-- Niger
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Niger' AND State = 'Niamey')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Niger', 'Nigerien', '+227', 'NE', 'NER', 562, NEWID(), 1, 'NGN', NULL, NULL, 'Niamey');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Niger' AND State = 'Zinder')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Niger', 'Nigerien', '+227', 'NE', 'NER', 562, NEWID(), 1, 'NGN', NULL, NULL, 'Zinder');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Niger' AND State = 'Maradi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Niger', 'Nigerien', '+227', 'NE', 'NER', 562, NEWID(), 1, 'NGN', NULL, NULL, 'Maradi');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Niger' AND State = 'Tahoua')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Niger', 'Nigerien', '+227', 'NE', 'NER', 562, NEWID(), 1, 'NGN', NULL, NULL, 'Tahoua');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Niger' AND State = 'Agadez')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Niger', 'Nigerien', '+227', 'NE', 'NER', 562, NEWID(), 1, 'NGN', NULL, NULL, 'Agadez');
END
-- Lebanon
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lebanon' AND State = 'Beirut')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lebanon', 'Lebanese', '+961', 'LB', 'LBN', 422, NEWID(), 1, 'LBP', NULL, NULL, 'Beirut');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lebanon' AND State = 'Tripoli')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lebanon', 'Lebanese', '+961', 'LB', 'LBN', 422, NEWID(), 1, 'LBP', NULL, NULL, 'Tripoli');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lebanon' AND State = 'Sidon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lebanon', 'Lebanese', '+961', 'LB', 'LBN', 422, NEWID(), 1, 'LBP', NULL, NULL, 'Sidon');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lebanon' AND State = 'Tyre')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lebanon', 'Lebanese', '+961', 'LB', 'LBN', 422, NEWID(), 1, 'LBP', NULL, NULL, 'Tyre');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lebanon' AND State = 'Zahle')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lebanon', 'Lebanese', '+961', 'LB', 'LBN', 422, NEWID(), 1, 'LBP', NULL, NULL, 'Zahle');
END

-- Guam
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guam' AND State = 'Hagåtña')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guam', 'Guamanian', '+1-671', 'GU', 'GUM', 316, NEWID(), 1, 'USD', NULL, NULL, 'Hagåtña');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guam' AND State = 'Dededo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guam', 'Guamanian', '+1-671', 'GU', 'GUM', 316, NEWID(), 1, 'USD', NULL, NULL, 'Dededo');
END

-- Comoros
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Comoros' AND State = 'Moroni')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Comoros', 'Comorian', '+269', 'KM', 'COM', 174, NEWID(), 1, 'KMF', NULL, NULL, 'Moroni');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Comoros' AND State = 'Moutsamoudou')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Comoros', 'Comorian', '+269', 'KM', 'COM', 174, NEWID(), 1, 'KMF', NULL, NULL, 'Moutsamoudou');
END

-- Heard Island and McDonald Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Heard Island and McDonald Islands' AND State = 'Heard Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Heard Island and McDonald Islands', 'Australian', '+61', 'HM', 'HMD', 334, NEWID(), 1, 'AUD', NULL, NULL, 'Heard Island');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Heard Island and McDonald Islands' AND State = 'McDonald Islands')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Heard Island and McDonald Islands', 'Australian', '+61', 'HM', 'HMD', 334, NEWID(), 1, 'AUD', NULL, NULL, 'McDonald Islands');
END

-- Bosnia and Herzegovina
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bosnia and Herzegovina' AND State = 'Sarajevo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bosnia and Herzegovina', 'Bosnian', '+387', 'BA', 'BIH', 70, NEWID(), 1, 'BAM', NULL, NULL, 'Sarajevo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bosnia and Herzegovina' AND State = 'Mostar')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bosnia and Herzegovina', 'Bosnian', '+387', 'BA', 'BIH', 70, NEWID(), 1, 'BAM', NULL, NULL, 'Mostar');
END

-- Jordan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jordan' AND State = 'Amman')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jordan', 'Jordanian', '+962', 'JO', 'JOR', 400, NEWID(), 1, 'JOD', NULL, NULL, 'Amman');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jordan' AND State = 'Zarqa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jordan', 'Jordanian', '+962', 'JO', 'JOR', 400, NEWID(), 1, 'JOD', NULL, NULL, 'Zarqa');
END

-- Saba
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saba' AND State = 'The Bottom')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saba', 'Saban', '+599', 'BQ', 'BES', 535, NEWID(), 1, 'USD', NULL, NULL, 'The Bottom');
END

-- Sierra Leone
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sierra Leone' AND State = 'Freetown')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sierra Leone', 'Sierra Leonean', '+232', 'SL', 'SLE', 694, NEWID(), 1, 'SLL', NULL, NULL, 'Freetown');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sierra Leone' AND State = 'Bo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sierra Leone', 'Sierra Leonean', '+232', 'SL', 'SLE', 694, NEWID(), 1, 'SLL', NULL, NULL, 'Bo');
END

-- Korea (the Republic of)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Republic of)' AND State = 'Seoul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Republic of)', 'South Korean', '+82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Seoul');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Republic of)' AND State = 'Busan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Republic of)', 'South Korean', '+82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Busan');
END

-- Syria
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Syria' AND State = 'Damascus')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Syria', 'Syrian', '+963', 'SY', 'SYR', 760, NEWID(), 1, 'SYP', NULL, NULL, 'Damascus');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Syria' AND State = 'Aleppo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Syria', 'Syrian', '+963', 'SY', 'SYR', 760, NEWID(), 1, 'SYP', NULL, NULL, 'Aleppo');
END
-- Suriname
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Suriname' AND State = 'Paramaribo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Suriname', 'Surinamese', '+597', 'SR', 'SUR', 740, NEWID(), 1, 'SRD', NULL, NULL, 'Paramaribo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Suriname' AND State = 'Nickerie')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Suriname', 'Surinamese', '+597', 'SR', 'SUR', 740, NEWID(), 1, 'SRD', NULL, NULL, 'Nickerie');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Suriname' AND State = 'Wanica')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Suriname', 'Surinamese', '+597', 'SR', 'SUR', 740, NEWID(), 1, 'SRD', NULL, NULL, 'Wanica');
END

-- Palestine, State of
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Palestine, State of' AND State = 'Ramallah')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Palestine, State of', 'Palestinian', '+970', 'PS', 'PSE', 275, NEWID(), 1, 'ILS', NULL, NULL, 'Ramallah');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Palestine, State of' AND State = 'Gaza City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Palestine, State of', 'Palestinian', '+970', 'PS', 'PSE', 275, NEWID(), 1, 'ILS', NULL, NULL, 'Gaza City');
END

-- Republic of the Congo
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Republic of the Congo' AND State = 'Brazzaville')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Republic of the Congo', 'Congolese', '+242', 'CG', 'COG', 178, NEWID(), 1, 'CDF', NULL, NULL, 'Brazzaville');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Republic of the Congo' AND State = 'Pointe-Noire')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Republic of the Congo', 'Congolese', '+242', 'CG', 'COG', 178, NEWID(), 1, 'CDF', NULL, NULL, 'Pointe-Noire');
END

-- Guinea-Bissau
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guinea-Bissau' AND State = 'Bissau')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guinea-Bissau', 'Guinean', '+245', 'GW', 'GNB', 624, NEWID(), 1, 'GNF', NULL, NULL, 'Bissau');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guinea-Bissau' AND State = 'Bolama')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guinea-Bissau', 'Guinean', '+245', 'GW', 'GNB', 624, NEWID(), 1, 'GNF', NULL, NULL, 'Bolama');
END

-- Bahamas
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bahamas' AND State = 'Nassau')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bahamas', 'Bahamian', '+1-242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Nassau');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bahamas' AND State = 'Freeport')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bahamas', 'Bahamian', '+1-242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Freeport');
END

-- Martinique
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Martinique' AND State = 'Fort-de-France')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Martinique', 'Martinican', '+596', 'MQ', 'MTQ', 474, NEWID(), 1, 'EUR', NULL, NULL, 'Fort-de-France');
END

-- Costa Rica
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Costa Rica' AND State = 'San José')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Costa Rica', 'Costa Rican', '+506', 'CR', 'CRI', 188, NEWID(), 1, 'CRC', NULL, NULL, 'San José');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Costa Rica' AND State = 'Alajuela')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Costa Rica', 'Costa Rican', '+506', 'CR', 'CRI', 188, NEWID(), 1, 'CRC', NULL, NULL, 'Alajuela');
END

-- Sri Lanka
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sri Lanka' AND State = 'Colombo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sri Lanka', 'Sri Lankan', '+94', 'LK', 'LKA', 144, NEWID(), 1, 'LKR', NULL, NULL, 'Colombo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sri Lanka' AND State = 'Kandy')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sri Lanka', 'Sri Lankan', '+94', 'LK', 'LKA', 144, NEWID(), 1, 'LKR', NULL, NULL, 'Kandy');
END

-- Andorra
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Andorra' AND State = 'Andorra la Vella')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Andorra', 'Andorran', '+376', 'AD', 'AND', 20, NEWID(), 1, 'EUR', NULL, NULL, 'Andorra la Vella');
END

-- Ecuador
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ecuador' AND State = 'Quito')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ecuador', 'Ecuadorian', '+593', 'EC', 'ECU', 218, NEWID(), 1, 'USD', NULL, NULL, 'Quito');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ecuador' AND State = 'Guayaquil')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ecuador', 'Ecuadorian', '+593', 'EC', 'ECU', 218, NEWID(), 1, 'USD', NULL, NULL, 'Guayaquil');
END

-- Curaçao
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Curaçao' AND State = 'Willemstad')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Curaçao', 'Curaçaoan', '+599', 'CW', 'CUW', 531, NEWID(), 1, 'ANG', NULL, NULL, 'Willemstad');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Switzerland' AND State = 'Zurich')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Switzerland', 'Swiss', '+41', 'CH', 'CHE', 756, NEWID(), 1, 'CHF', NULL, NULL, 'Zurich');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Switzerland' AND State = 'Bern')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Switzerland', 'Swiss', '+41', 'CH', 'CHE', 756, NEWID(), 1, 'CHF', NULL, NULL, 'Bern');
END
-- Add more: Vaud, Geneva, Basel-Stadt, Ticino, Valais, St. Gallen, Graubünden, Aargau, Fribourg, Luzern, Thurgau, Solothurn, Neuchâtel, Schwyz
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Spain' AND State = 'Madrid')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Spain', 'Spanish', '+34', 'ES', 'ESP', 724, NEWID(), 1, 'EUR', NULL, NULL, 'Madrid');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Spain' AND State = 'Catalonia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Spain', 'Spanish', '+34', 'ES', 'ESP', 724, NEWID(), 1, 'EUR', NULL, NULL, 'Catalonia');
END
-- Add more: Andalusia, Valencian Community, Galicia, Castile and León, Basque Country, Canary Islands, Castilla-La Mancha, Murcia, Aragon, Balearic Islands, Extremadura, Asturias, Navarre, Cantabria
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sudan' AND State = 'Khartoum')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sudan', 'Sudanese', '+249', 'SD', 'SDN', 729, NEWID(), 1, 'SDG', NULL, NULL, 'Khartoum');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sudan' AND State = 'Darfur')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sudan', 'Sudanese', '+249', 'SD', 'SDN', 729, NEWID(), 1, 'SDG', NULL, NULL, 'Darfur');
END
-- Add more: Kassala, Gezira, White Nile, Blue Nile, Northern, Red Sea, Sennar, North Kordofan, South Kordofan, Gedaref, River Nile, Central Darfur, East Darfur, West Darfur
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tunisia' AND State = 'Tunis')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tunisia', 'Tunisian', '+216', 'TN', 'TUN', 788, NEWID(), 1, 'TND', NULL, NULL, 'Tunis');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tunisia' AND State = 'Sfax')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tunisia', 'Tunisian', '+216', 'TN', 'TUN', 788, NEWID(), 1, 'TND', NULL, NULL, 'Sfax');
END
-- Add more: Sousse, Kairouan, Gabès, Bizerte, Monastir, Ariana, Médenine, Nabeul, Béja, Ben Arous, Siliana, Mahdia, Zaghouan, Kebili

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Slovenia' AND State = 'Ljubljana')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Slovenia', 'Slovenian', '+386', 'SI', 'SVN', 705, NEWID(), 1, 'EUR', NULL, NULL, 'Ljubljana');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Slovenia' AND State = 'Maribor')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Slovenia', 'Slovenian', '+386', 'SI', 'SVN', 705, NEWID(), 1, 'EUR', NULL, NULL, 'Maribor');
END
-- Add more: Celje, Kranj, Velenje, Koper, Novo Mesto, Ptuj, Trbovlje, Kamnik, Jesenice, Domžale, Škofja Loka, Nova Gorica, Murska Sobota
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Svalbard, Jan Mayen' AND State = 'Svalbard')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Svalbard, Jan Mayen', 'Norwegian', '+47', 'SJ', 'SJM', 744, NEWID(), 1, 'NOK', NULL, NULL, 'Svalbard');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Svalbard, Jan Mayen' AND State = 'Jan Mayen')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Svalbard, Jan Mayen', 'Norwegian', '+47', 'SJ', 'SJM', 744, NEWID(), 1, 'NOK', NULL, NULL, 'Jan Mayen');
END
-- Add more: Spitsbergen, Nordaustlandet, Edgeøya, Barentsøya, Kong Karls Land, Kvitøya, Hopen, Bear Island

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tokelau' AND State = 'Tokelau')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tokelau', 'Tokelauan', '+690', 'TK', 'TKL', 772, NEWID(), 1, 'NZD', NULL, NULL, 'Tokelau');
END

-- Türkiye (Turkey)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Türkiye' AND State = 'Istanbul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Türkiye', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Istanbul');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Türkiye' AND State = 'Ankara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Türkiye', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Ankara');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Türkiye' AND State = 'Izmir')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Türkiye', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Izmir');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Türkiye' AND State = 'Antalya')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Türkiye', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Antalya');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Türkiye' AND State = 'Bursa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Türkiye', 'Turkish', '+90', 'TR', 'TUR', 792, NEWID(), 1, 'TRY', NULL, NULL, 'Bursa');
END

-- Morocco
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Morocco' AND State = 'Rabat')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Morocco', 'Moroccan', '+212', 'MA', 'MAR', 504, NEWID(), 1, 'MAD', NULL, NULL, 'Rabat');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Morocco' AND State = 'Casablanca')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Morocco', 'Moroccan', '+212', 'MA', 'MAR', 504, NEWID(), 1, 'MAD', NULL, NULL, 'Casablanca');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Morocco' AND State = 'Marrakech')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Morocco', 'Moroccan', '+212', 'MA', 'MAR', 504, NEWID(), 1, 'MAD', NULL, NULL, 'Marrakech');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Morocco' AND State = 'Fes')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Morocco', 'Moroccan', '+212', 'MA', 'MAR', 504, NEWID(), 1, 'MAD', NULL, NULL, 'Fes');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Morocco' AND State = 'Tangier')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Morocco', 'Moroccan', '+212', 'MA', 'MAR', 504, NEWID(), 1, 'MAD', NULL, NULL, 'Tangier');
END

-- Mayotte
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mayotte' AND State = 'Mamoudzou')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mayotte', 'Mahoran', '+262', 'YT', 'MYT', 175, NEWID(), 1, 'EUR', NULL, NULL, 'Mamoudzou');
END

-- Bulgaria
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bulgaria' AND State = 'Sofia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bulgaria', 'Bulgarian', '+359', 'BG', 'BGR', 100, NEWID(), 1, 'BGN', NULL, NULL, 'Sofia');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bulgaria' AND State = 'Plovdiv')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bulgaria', 'Bulgarian', '+359', 'BG', 'BGR', 100, NEWID(), 1, 'BGN', NULL, NULL, 'Plovdiv');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bulgaria' AND State = 'Varna')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bulgaria', 'Bulgarian', '+359', 'BG', 'BGR', 100, NEWID(), 1, 'BGN', NULL, NULL, 'Varna');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bulgaria' AND State = 'Burgas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bulgaria', 'Bulgarian', '+359', 'BG', 'BGR', 100, NEWID(), 1, 'BGN', NULL, NULL, 'Burgas');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bulgaria' AND State = 'Ruse')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bulgaria', 'Bulgarian', '+359', 'BG', 'BGR', 100, NEWID(), 1, 'BGN', NULL, NULL, 'Ruse');
END

-- Equatorial Guinea
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Equatorial Guinea' AND State = 'Malabo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Equatorial Guinea', 'Equatorial Guinean', '+240', 'GQ', 'GNQ', 226, NEWID(), 1, 'GNF', NULL, NULL, 'Malabo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Equatorial Guinea' AND State = 'Bata')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Equatorial Guinea', 'Equatorial Guinean', '+240', 'GQ', 'GNQ', 226, NEWID(), 1, 'GNF', NULL, NULL, 'Bata');
END

-- Ukraine
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ukraine' AND State = 'Kyiv')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ukraine', 'Ukrainian', '+380', 'UA', 'UKR', 804, NEWID(), 1, 'UAH', NULL, NULL, 'Kyiv');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ukraine' AND State = 'Lviv')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ukraine', 'Ukrainian', '+380', 'UA', 'UKR', 804, NEWID(), 1, 'UAH', NULL, NULL, 'Lviv');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ukraine' AND State = 'Odessa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ukraine', 'Ukrainian', '+380', 'UA', 'UKR', 804, NEWID(), 1, 'UAH', NULL, NULL, 'Odessa');
END

-- Korea, North (North Korea)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, North' AND State = 'Pyongyang')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, North', 'North Korean', '+850', 'KP', 'PRK', 408, NEWID(), 1, 'KPW', NULL, NULL, 'Pyongyang');
END

-- Fiji
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Fiji' AND State = 'Suva')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Fiji', 'Fijian', '+679', 'FJ', 'FJI', 242, NEWID(), 1, 'FJD', NULL, NULL, 'Suva');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Fiji' AND State = 'Nadi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Fiji', 'Fijian', '+679', 'FJ', 'FJI', 242, NEWID(), 1, 'FJD', NULL, NULL, 'Nadi');
END

-- Sao Tome and Principe
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sao Tome and Principe' AND State = 'São Tomé')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sao Tome and Principe', 'Sao Tomean', '+239', 'ST', 'STP', 678, NEWID(), 1, 'STN', NULL, NULL, 'São Tomé');
END

-- Vanuatu
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Vanuatu' AND State = 'Port Vila')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Vanuatu', 'Ni-Vanuatu', '+678', 'VU', 'VUT', 548, NEWID(), 1, 'VUV', NULL, NULL, 'Port Vila');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Vanuatu' AND State = 'Luganville')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Vanuatu', 'Ni-Vanuatu', '+678', 'VU', 'VUT', 548, NEWID(), 1, 'VUV', NULL, NULL, 'Luganville');
END
-- Saint Martin (French part)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Martin (French part)' AND State = 'Marigot')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Martin (French part)', 'Saint Martiner', '+590', 'MF', 'MAF', 663, NEWID(), 1, 'EUR', NULL, NULL, 'Marigot');
END

-- Liechtenstein
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Liechtenstein' AND State = 'Vaduz')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Liechtenstein', 'Liechtensteinian', '+423', 'LI', 'LIE', 438, NEWID(), 1, 'CHF', NULL, NULL, 'Vaduz');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Liechtenstein' AND State = 'Schaan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Liechtenstein', 'Liechtensteinian', '+423', 'LI', 'LIE', 438, NEWID(), 1, 'CHF', NULL, NULL, 'Schaan');
END

-- Gambia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Gambia' AND State = 'Banjul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Gambia', 'Gambian', '+220', 'GM', 'GMB', 270, NEWID(), 1, 'GMD', NULL, NULL, 'Banjul');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Gambia' AND State = 'Kanifing')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Gambia', 'Gambian', '+220', 'GM', 'GMB', 270, NEWID(), 1, 'GMD', NULL, NULL, 'Kanifing');
END

-- Benin
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Benin' AND State = 'Porto-Novo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Benin', 'Beninese', '+229', 'BJ', 'BEN', 204, NEWID(), 1, 'XOF', NULL, NULL, 'Porto-Novo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Benin' AND State = 'Cotonou')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Benin', 'Beninese', '+229', 'BJ', 'BEN', 204, NEWID(), 1, 'XOF', NULL, NULL, 'Cotonou');
END

-- Cyprus
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cyprus' AND State = 'Nicosia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cyprus', 'Cypriot', '+357', 'CY', 'CYP', 196, NEWID(), 1, 'CYP', NULL, NULL, 'Nicosia');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cyprus' AND State = 'Limassol')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cyprus', 'Cypriot', '+357', 'CY', 'CYP', 196, NEWID(), 1, 'CYP', NULL, NULL, 'Limassol');
END

-- Tanzania, the United Republic of
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tanzania, the United Republic of' AND State = 'Dodoma')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tanzania, the United Republic of', 'Tanzanian', '+255', 'TZ', 'TZA', 834, NEWID(), 1, 'TZS', NULL, NULL, 'Dodoma');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tanzania, the United Republic of' AND State = 'Dar es Salaam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tanzania, the United Republic of', 'Tanzanian', '+255', 'TZ', 'TZA', 834, NEWID(), 1, 'TZS', NULL, NULL, 'Dar es Salaam');
END

-- Virgin Islands (British)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Virgin Islands (British)' AND State = 'Road Town')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Virgin Islands (British)', 'British Virgin Islander', '+1-284', 'VG', 'VGB', 92, NEWID(), 1, 'USD', NULL, NULL, 'Road Town');
END

-- Paraguay
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Paraguay' AND State = 'Asunción')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Paraguay', 'Paraguayan', '+595', 'PY', 'PRY', 600, NEWID(), 1, 'PYG', NULL, NULL, 'Asunción');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Paraguay' AND State = 'Ciudad del Este')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Paraguay', 'Paraguayan', '+595', 'PY', 'PRY', 600, NEWID(), 1, 'PYG', NULL, NULL, 'Ciudad del Este');
END

-- Iceland
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Iceland' AND State = 'Reykjavik')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Iceland', 'Icelander', '+354', 'IS', 'ISL', 352, NEWID(), 1, 'ISK', NULL, NULL, 'Reykjavik');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Iceland' AND State = 'Akureyri')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Iceland', 'Icelander', '+354', 'IS', 'ISL', 352, NEWID(), 1, 'ISK', NULL, NULL, 'Akureyri');
END

-- Ivory Coast
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ivory Coast' AND State = 'Yamoussoukro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ivory Coast', 'Ivorian', '+225', 'CI', 'CIV', 384, NEWID(), 1, 'CFA', NULL, NULL, 'Yamoussoukro');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ivory Coast' AND State = 'Abidjan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ivory Coast', 'Ivorian', '+225', 'CI', 'CIV', 384, NEWID(), 1, 'CFA', NULL, NULL, 'Abidjan');
END
-- Chile
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Chile' AND State = 'Santiago')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Chile', 'Chilean', '+56', 'CL', 'CHL', 152, NEWID(), 1, 'CLP', NULL, NULL, 'Santiago');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Chile' AND State = 'Valparaíso')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Chile', 'Chilean', '+56', 'CL', 'CHL', 152, NEWID(), 1, 'CLP', NULL, NULL, 'Valparaíso');
END

-- Burma (Myanmar)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Burma' AND State = 'Naypyidaw')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Burma', 'Burmese', '+95', 'MM', 'MMR', 104, NEWID(), 1, 'MMK', NULL, NULL, 'Naypyidaw');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Burma' AND State = 'Yangon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Burma', 'Burmese', '+95', 'MM', 'MMR', 104, NEWID(), 1, 'MMK', NULL, NULL, 'Yangon');
END

-- Trinidad and Tobago
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Trinidad and Tobago' AND State = 'Port of Spain')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Trinidad and Tobago', 'Trinidadian', '+1-868', 'TT', 'TTO', 780, NEWID(), 1, 'TTD', NULL, NULL, 'Port of Spain');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Trinidad and Tobago' AND State = 'San Fernando')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Trinidad and Tobago', 'Trinidadian', '+1-868', 'TT', 'TTO', 780, NEWID(), 1, 'TTD', NULL, NULL, 'San Fernando');
END

-- Kuwait
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Kuwait' AND State = 'Kuwait City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Kuwait', 'Kuwaiti', '+965', 'KW', 'KWT', 414, NEWID(), 1, 'KWD', NULL, NULL, 'Kuwait City');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Kuwait' AND State = 'Al Ahmadi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Kuwait', 'Kuwaiti', '+965', 'KW', 'KWT', 414, NEWID(), 1, 'KWD', NULL, NULL, 'Al Ahmadi');
END

-- Réunion
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Réunion' AND State = 'Saint-Denis')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Réunion', 'Réunionese', '+262', 'RE', 'REU', 638, NEWID(), 1, 'EUR', NULL, NULL, 'Saint-Denis');
END

-- Northern Mariana Islands (the)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Northern Mariana Islands (the)' AND State = 'Saipan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Northern Mariana Islands (the)', 'Northern Marianan', '+1-670', 'MP', 'MNP', 580, NEWID(), 1, 'USD', NULL, NULL, 'Saipan');
END

-- Slovakia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Slovakia' AND State = 'Bratislava')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Slovakia', 'Slovak', '+421', 'SK', 'SVK', 703, NEWID(), 1, 'EUR', NULL, NULL, 'Bratislava');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Slovakia' AND State = 'Košice')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Slovakia', 'Slovak', '+421', 'SK', 'SVK', 703, NEWID(), 1, 'EUR', NULL, NULL, 'Košice');
END

-- Argentina
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Argentina' AND State = 'Buenos Aires')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Argentina', 'Argentine', '+54', 'AR', 'ARG', 32, NEWID(), 1, 'ARS', NULL, NULL, 'Buenos Aires');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Argentina' AND State = 'Córdoba')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Argentina', 'Argentine', '+54', 'AR', 'ARG', 32, NEWID(), 1, 'ARS', NULL, NULL, 'Córdoba');
END

-- Gibraltar
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Gibraltar' AND State = 'Gibraltar')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Gibraltar', 'Gibraltarian', '+350', 'GI', 'GIB', 292, NEWID(), 1, 'GIP', NULL, NULL, 'Gibraltar');
END

-- Bhutan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bhutan' AND State = 'Thimphu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bhutan', 'Bhutanese', '+975', 'BT', 'BTN', 64, NEWID(), 1, 'BTN', NULL, NULL, 'Thimphu');
END

-- Christmas Island
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Christmas Island' AND State = 'Flying Fish Cove')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Christmas Island', 'Christmas Islander', '+61', 'CX', 'CXR', 162, NEWID(), 1, 'AUD', NULL, NULL, 'Flying Fish Cove');
END
-- Austria
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Austria' AND State = 'Vienna')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Austria', 'Austrian', '+43', 'AT', 'AUT', 40, NEWID(), 1, 'EUR', NULL, NULL, 'Vienna');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Austria' AND State = 'Graz')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Austria', 'Austrian', '+43', 'AT', 'AUT', 40, NEWID(), 1, 'EUR', NULL, NULL, 'Graz');
END

-- Malawi
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Malawi' AND State = 'Lilongwe')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Malawi', 'Malawian', '+265', 'MW', 'MWI', 454, NEWID(), 1, 'MWK', NULL, NULL, 'Lilongwe');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Malawi' AND State = 'Blantyre')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Malawi', 'Malawian', '+265', 'MW', 'MWI', 454, NEWID(), 1, 'MWK', NULL, NULL, 'Blantyre');
END

-- Maldives
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Maldives' AND State = 'Malé')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Maldives', 'Maldivian', '+960', 'MV', 'MDV', 462, NEWID(), 1, 'MVR', NULL, NULL, 'Malé');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Maldives' AND State = 'Addu City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Maldives', 'Maldivian', '+960', 'MV', 'MDV', 462, NEWID(), 1, 'MVR', NULL, NULL, 'Addu City');
END

-- Cabo Verde
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cabo Verde' AND State = 'Praia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cabo Verde', 'Cape Verdean', '+238', 'CV', 'CPV', 132, NEWID(), 1, 'CVE', NULL, NULL, 'Praia');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cabo Verde' AND State = 'Mindelo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cabo Verde', 'Cape Verdean', '+238', 'CV', 'CPV', 132, NEWID(), 1, 'CVE', NULL, NULL, 'Mindelo');
END

-- Barbados
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Barbados' AND State = 'Bridgetown')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Barbados', 'Barbadian', '+1-246', 'BB', 'BRB', 52, NEWID(), 1, 'BBD', NULL, NULL, 'Bridgetown');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Barbados' AND State = 'Speightstown')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Barbados', 'Barbadian', '+1-246', 'BB', 'BRB', 52, NEWID(), 1, 'BBD', NULL, NULL, 'Speightstown');
END

-- Niger (the)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Niger' AND State = 'Niamey')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Niger', 'Nigerien', '+227', 'NE', 'NER', 562, NEWID(), 1, 'NGN', NULL, NULL, 'Niamey');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Niger' AND State = 'Zinder')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Niger', 'Nigerien', '+227', 'NE', 'NER', 562, NEWID(), 1, 'NGN', NULL, NULL, 'Zinder');
END

-- Taiwan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Taiwan' AND State = 'Taipei')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Taiwan', 'Taiwanese', '+886', 'TW', 'TWN', 158, NEWID(), 1, 'TWD', NULL, NULL, 'Taipei');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Taiwan' AND State = 'Kaohsiung')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Taiwan', 'Taiwanese', '+886', 'TW', 'TWN', 158, NEWID(), 1, 'TWD', NULL, NULL, 'Kaohsiung');
END

-- Malta
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Malta' AND State = 'Valletta')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Malta', 'Maltese', '+356', 'MT', 'MLT', 470, NEWID(), 1, 'EUR', NULL, NULL, 'Valletta');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Malta' AND State = 'Mosta')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Malta', 'Maltese', '+356', 'MT', 'MLT', 470, NEWID(), 1, 'EUR', NULL, NULL, 'Mosta');
END

-- Madagascar
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Madagascar' AND State = 'Antananarivo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Madagascar', 'Malagasy', '+261', 'MG', 'MDG', 450, NEWID(), 1, 'MGA', NULL, NULL, 'Antananarivo');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Madagascar' AND State = 'Toamasina')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Madagascar', 'Malagasy', '+261', 'MG', 'MDG', 450, NEWID(), 1, 'MGA', NULL, NULL, 'Toamasina');
END

-- Mongolia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mongolia' AND State = 'Ulaanbaatar')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mongolia', 'Mongolian', '+976', 'MN', 'MNG', 496, NEWID(), 1, 'MNT', NULL, NULL, 'Ulaanbaatar');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mongolia' AND State = 'Erdenet')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mongolia', 'Mongolian', '+976', 'MN', 'MNG', 496, NEWID(), 1, 'MNT', NULL, NULL, 'Erdenet');
END

-- Lesotho
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lesotho' AND State = 'Maseru')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lesotho', 'Mosotho', '+266', 'LS', 'LSO', 426, NEWID(), 1, 'LSL', NULL, NULL, 'Maseru');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lesotho' AND State = 'Teyateyaneng')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lesotho', 'Mosotho', '+266', 'LS', 'LSO', 426, NEWID(), 1, 'LSL', NULL, NULL, 'Teyateyaneng');
END
-- Congo (Congo-Brazzaville)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Congo (Congo-Brazzaville)' AND State = 'Brazzaville')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Congo (Congo-Brazzaville)', 'Congolese', '+242', 'CG', 'COG', 178, NEWID(), 1, 'CDF', NULL, NULL, 'Brazzaville');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Congo (Congo-Brazzaville)' AND State = 'Pointe-Noire')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Congo (Congo-Brazzaville)', 'Congolese', '+242', 'CG', 'COG', 178, NEWID(), 1, 'CDF', NULL, NULL, 'Pointe-Noire');
END

-- Republic of Macedonia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Republic of Macedonia' AND State = 'Skopje')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Republic of Macedonia', 'Macedonian', '+389', 'MK', 'MKD', 807, NEWID(), 1, 'MKD', NULL, NULL, 'Skopje');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Republic of Macedonia' AND State = 'Bitola')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Republic of Macedonia', 'Macedonian', '+389', 'MK', 'MKD', 807, NEWID(), 1, 'MKD', NULL, NULL, 'Bitola');
END

-- Guyana
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guyana' AND State = 'Georgetown')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guyana', 'Guyanese', '+592', 'GY', 'GUY', 328, NEWID(), 1, 'GYD', NULL, NULL, 'Georgetown');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guyana' AND State = 'Linden')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guyana', 'Guyanese', '+592', 'GY', 'GUY', 328, NEWID(), 1, 'GYD', NULL, NULL, 'Linden');
END

-- Cocos (Keeling) Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cocos (Keeling) Islands' AND State = 'West Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cocos (Keeling) Islands', 'Cocos Islander', '+61', 'CC', 'CCK', 166, NEWID(), 1, 'AUD', NULL, NULL, 'West Island');
END

-- Cook Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cook Islands' AND State = 'Avarua')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cook Islands', 'Cook Islander', '+682', 'CK', 'COK', 184, NEWID(), 1, 'NZD', NULL, NULL, 'Avarua');
END

-- Papua New Guinea
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Papua New Guinea' AND State = 'Port Moresby')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Papua New Guinea', 'Papua New Guinean', '+675', 'PG', 'PNG', 598, NEWID(), 1, 'PGK', NULL, NULL, 'Port Moresby');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Papua New Guinea' AND State = 'Lae')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Papua New Guinea', 'Papua New Guinean', '+675', 'PG', 'PNG', 598, NEWID(), 1, 'PGK', NULL, NULL, 'Lae');
END

-- Afghanistan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Afghanistan' AND State = 'Kabul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Afghanistan', 'Afghan', '+93', 'AF', 'AFG', 4, NEWID(), 1, 'AFN', NULL, NULL, 'Kabul');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Afghanistan' AND State = 'Kandahar')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Afghanistan', 'Afghan', '+93', 'AF', 'AFG', 4, NEWID(), 1, 'AFN', NULL, NULL, 'Kandahar');
END

-- Oman
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Oman' AND State = 'Muscat')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Oman', 'Omani', '+968', 'OM', 'OMN', 512, NEWID(), 1, 'OMR', NULL, NULL, 'Muscat');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Oman' AND State = 'Salalah')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Oman', 'Omani', '+968', 'OM', 'OMN', 512, NEWID(), 1, 'OMR', NULL, NULL, 'Salalah');
END

-- Rwanda
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Rwanda' AND State = 'Kigali')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Rwanda', 'Rwandan', '+250', 'RW', 'RWA', 646, NEWID(), 1, 'RWF', NULL, NULL, 'Kigali');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Rwanda' AND State = 'Butare')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Rwanda', 'Rwandan', '+250', 'RW', 'RWA', 646, NEWID(), 1, 'RWF', NULL, NULL, 'Butare');
END

-- Micronesia (Federated States of)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Micronesia (Federated States of)' AND State = 'Palikir')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Micronesia (Federated States of)', 'Micronesian', '+691', 'FM', 'FSM', 583, NEWID(), 1, 'USD', NULL, NULL, 'Palikir');
END

-- Côte d'Ivoire
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Côte d''Ivoire' AND State = 'Yamoussoukro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Côte d''Ivoire', 'Ivorian', '+225', 'CI', 'CIV', 384, NEWID(), 1, 'CFA', NULL, NULL, 'Yamoussoukro');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Côte d''Ivoire' AND State = 'Abidjan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Côte d''Ivoire', 'Ivorian', '+225', 'CI', 'CIV', 384, NEWID(), 1, 'CFA', NULL, NULL, 'Abidjan');
END


-- Uzbekistan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uzbekistan' AND State = 'Tashkent')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uzbekistan', 'Uzbek', '+998', 'UZ', 'UZB', 860, NEWID(), 1, 'UZS', NULL, NULL, 'Tashkent');
END

-- Saint Pierre and Miquelon
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Pierre and Miquelon' AND State = 'Saint-Pierre')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Pierre and Miquelon', 'Saint Pierre and Miquelonese', '+508', 'PM', 'SPM', 666, NEWID(), 1, 'EUR', NULL, NULL, 'Saint-Pierre');
END

-- Eswatini
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Eswatini' AND State = 'Mbabane')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Eswatini', 'Swazi', '+268', 'SZ', 'SWZ', 748, NEWID(), 1, 'SZL', NULL, NULL, 'Mbabane');
END

-- Guinea
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guinea' AND State = 'Conakry')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guinea', 'Guinean', '+224', 'GN', 'GIN', 324, NEWID(), 1, 'GNF', NULL, NULL, 'Conakry');
END

-- French Guiana
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'French Guiana' AND State = 'Cayenne')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'French Guiana', 'French Guianese', '+594', 'GF', 'GUF', 254, NEWID(), 1, 'EUR', NULL, NULL, 'Cayenne');
END
-- Russia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russia' AND State = 'Moscow')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russia', 'Russian', '+7', 'RU', 'RUS', 643, NEWID(), 1, 'RUB', NULL, NULL, 'Moscow');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russia' AND State = 'Saint Petersburg')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russia', 'Russian', '+7', 'RU', 'RUS', 643, NEWID(), 1, 'RUB', NULL, NULL, 'Saint Petersburg');
END

-- South Georgia and the South Sandwich Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Georgia and the South Sandwich Islands' AND State = 'King Edward Point')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Georgia and the South Sandwich Islands', 'British', '+500', 'GS', 'SGS', 239, NEWID(), 1, 'GBP', NULL, NULL, 'King Edward Point');
END

-- Tajikistan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tajikistan' AND State = 'Dushanbe')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tajikistan', 'Tajik', '+992', 'TJ', 'TJK', 762, NEWID(), 1, 'TJS', NULL, NULL, 'Dushanbe');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tajikistan' AND State = 'Khujand')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tajikistan', 'Tajik', '+992', 'TJ', 'TJK', 762, NEWID(), 1, 'TJS', NULL, NULL, 'Khujand');
END

-- Palau
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Palau' AND State = 'Ngerulmud')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Palau', 'Palauan', '+680', 'PW', 'PLW', 585, NEWID(), 1, 'USD', NULL, NULL, 'Ngerulmud');
END

-- Qatar
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Qatar' AND State = 'Doha')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Qatar', 'Qatari', '+974', 'QA', 'QAT', 634, NEWID(), 1, 'QAR', NULL, NULL, 'Doha');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Qatar' AND State = 'Al Rayyan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Qatar', 'Qatari', '+974', 'QA', 'QAT', 634, NEWID(), 1, 'QAR', NULL, NULL, 'Al Rayyan');
END

-- Seychelles
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Seychelles' AND State = 'Victoria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Seychelles', 'Seychellois', '+248', 'SC', 'SYC', 690, NEWID(), 1, 'SCR', NULL, NULL, 'Victoria');
END

-- Somalia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Somalia' AND State = 'Mogadishu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Somalia', 'Somali', '+252', 'SO', 'SOM', 706, NEWID(), 1, 'SOS', NULL, NULL, 'Mogadishu');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Somalia' AND State = 'Hargeisa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Somalia', 'Somali', '+252', 'SO', 'SOM', 706, NEWID(), 1, 'SOS', NULL, NULL, 'Hargeisa');
END

-- Sint Eustatius
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sint Eustatius' AND State = 'Oranjestad')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sint Eustatius', 'Sint Eustatius Islander', '+599', 'BQ', 'BES', 535, NEWID(), 1, 'USD', NULL, NULL, 'Oranjestad');
END

-- Armenia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Armenia' AND State = 'Yerevan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Armenia', 'Armenian', '+374', 'AM', 'ARM', 51, NEWID(), 1, 'AMD', NULL, NULL, 'Yerevan');
END

-- Saint Barthélemy
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Barthélemy' AND State = 'Gustavia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Barthélemy', 'Saint Barthélemian', '+590', 'BL', 'BLM', 652, NEWID(), 1, 'EUR', NULL, NULL, 'Gustavia');
END

-- Vatican City
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Vatican City' AND State = 'Vatican City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Vatican City', 'Vatican Citizen', '+39', 'VA', 'VAT', 336, NEWID(), 1, 'EUR', NULL, NULL, 'Vatican City');
END

-- Mauritania
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mauritania' AND State = 'Nouakchott')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mauritania', 'Mauritanian', '+222', 'MR', 'MRT', 478, NEWID(), 1, 'MRU', NULL, NULL, 'Nouakchott');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mauritania' AND State = 'Nouadhibou')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mauritania', 'Mauritanian', '+222', 'MR', 'MRT', 478, NEWID(), 1, 'MRU', NULL, NULL, 'Nouadhibou');
END
-- Insert for Tripoli
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Libya' AND State = 'Tripoli')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Libya', 'Libyan', '+218', 'LY', 'LBY', 434, NEWID(), 1, 'LYD', NULL, NULL, 'Tripoli');
END

-- Insert for Benghazi
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Libya' AND State = 'Benghazi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Libya', 'Libyan', '+218', 'LY', 'LBY', 434, NEWID(), 1, 'LYD', NULL, NULL, 'Benghazi');
END

-- Insert for The Valley
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Anguilla' AND State = 'The Valley')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Anguilla', 'Anguillan', '+1', 'AI', 'AIA', 660, NEWID(), 1, 'XCD', NULL, NULL, 'The Valley');
END

-- Insert for East End
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Anguilla' AND State = 'East End')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Anguilla', 'Anguillan', '+1', 'AI', 'AIA', 660, NEWID(), 1, 'XCD', NULL, NULL, 'East End');
END

-- Insert for Central
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uganda' AND State = 'Central')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uganda', 'Ugandan', '+256', 'UG', 'UGA', 800, NEWID(), 1, 'UGX', NULL, NULL, 'Central');
END

-- Insert for Eastern
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Uganda' AND State = 'Eastern')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Uganda', 'Ugandan', '+256', 'UG', 'UGA', 800, NEWID(), 1, 'UGX', NULL, NULL, 'Eastern');
END
-- Insert for Almaty
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Kazakhstan' AND State = 'Almaty')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Kazakhstan', 'Kazakhstani', '+7', 'KZ', 'KAZ', 398, NEWID(), 1, 'KZT', NULL, NULL, 'Almaty');
END

-- Insert for Astana
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Kazakhstan' AND State = 'Astana')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Kazakhstan', 'Kazakhstani', '+7', 'KZ', 'KAZ', 398, NEWID(), 1, 'KZT', NULL, NULL, 'Astana');
END
-- Insert for City of Hamilton
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bermuda' AND State = 'City of Hamilton')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bermuda', 'Bermudian', '+1', 'BM', 'BMU', 60, NEWID(), 1, 'BMD', NULL, NULL, 'City of Hamilton');
END

-- Insert for St. George's
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bermuda' AND State = 'St. George''s')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bermuda', 'Bermudian', '+1', 'BM', 'BMU', 60, NEWID(), 1, 'BMD', NULL, NULL, 'St. George''s');
END
-- Insert for Addis Ababa
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ethiopia' AND State = 'Addis Ababa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ethiopia', 'Ethiopian', '+251', 'ET', 'ETH', 231, NEWID(), 1, 'ETB', NULL, NULL, 'Addis Ababa');
END

-- Insert for Amhara
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ethiopia' AND State = 'Amhara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ethiopia', 'Ethiopian', '+251', 'ET', 'ETH', 231, NEWID(), 1, 'ETB', NULL, NULL, 'Amhara');
END

-- Insert for Oromia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Ethiopia' AND State = 'Oromia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Ethiopia', 'Ethiopian', '+251', 'ET', 'ETH', 231, NEWID(), 1, 'ETB', NULL, NULL, 'Oromia');
END
-- Insert for Bamako
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mali' AND State = 'Bamako')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mali', 'Malian', '+223', 'ML', 'MLI', 466, NEWID(), 1, 'XOF', NULL, NULL, 'Bamako');
END

-- Insert for Kayes
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mali' AND State = 'Kayes')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mali', 'Malian', '+223', 'ML', 'MLI', 466, NEWID(), 1, 'XOF', NULL, NULL, 'Kayes');
END

-- Insert for Mopti
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Mali' AND State = 'Mopti')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Mali', 'Malian', '+223', 'ML', 'MLI', 466, NEWID(), 1, 'XOF', NULL, NULL, 'Mopti');
END
-- Burundi
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Burundi' AND State = 'Bujumbura')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Burundi', 'Burundian', '+257', 'BI', 'BDI', 108, NEWID(), 1, 'BIF', NULL, NULL, 'Bujumbura');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Burundi' AND State = 'Gitega')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Burundi', 'Burundian', '+257', 'BI', 'BDI', 108, NEWID(), 1, 'BIF', NULL, NULL, 'Gitega');
END

-- Tuvalu
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tuvalu' AND State = 'Funafuti')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tuvalu', 'Tuvaluan', '+688', 'TV', 'TUV', 798, NEWID(), 1, 'AUD', NULL, NULL, 'Funafuti');
END

-- Montenegro
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montenegro' AND State = 'Podgorica')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montenegro', 'Montenegrin', '+382', 'ME', 'MNE', 499, NEWID(), 1, 'EUR', NULL, NULL, 'Podgorica');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Montenegro' AND State = 'Nikšić')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Montenegro', 'Montenegrin', '+382', 'ME', 'MNE', 499, NEWID(), 1, 'EUR', NULL, NULL, 'Nikšić');
END

-- Eritrea
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Eritrea' AND State = 'Asmara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Eritrea', 'Eritrean', '+291', 'ER', 'ERI', 232, NEWID(), 1, 'ERN', NULL, NULL, 'Asmara');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Eritrea' AND State = 'Mendefera')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Eritrea', 'Eritrean', '+291', 'ER', 'ERI', 232, NEWID(), 1, 'ERN', NULL, NULL, 'Mendefera');
END

-- Tonga
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tonga' AND State = 'Nukuʻalofa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tonga', 'Tongan', '+676', 'TO', 'TON', 776, NEWID(), 1, 'TOP', NULL, NULL, 'Nukuʻalofa');
END

-- Chad
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Chad' AND State = 'N''Djamena')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Chad', 'Chadian', '+235', 'TD', 'TCD', 148, NEWID(), 1, 'XAF', NULL, NULL, 'N''Djamena');
END

-- Saint Lucia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Saint Lucia' AND State = 'Castries')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Saint Lucia', 'Saint Lucian', '+1-758', 'LC', 'LCA', 662, NEWID(), 1, 'XCD', NULL, NULL, 'Castries');
END

-- Isle of Man
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Isle of Man' AND State = 'Douglas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Isle of Man', 'Manx', '+44-1624', 'IM', 'IMN', 833, NEWID(), 1, 'GBP', NULL, NULL, 'Douglas');
END

-- Solomon Islands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Solomon Islands' AND State = 'Honiara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Solomon Islands', 'Solomon Islander', '+677', 'SB', 'SLB', 90, NEWID(), 1, 'SBD', NULL, NULL, 'Honiara');
END

-- French Southern and Antarctic Lands
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'French Southern and Antarctic Lands' AND State = 'Port-aux-Français')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'French Southern and Antarctic Lands', 'French', '+262', 'TF', 'ATF', 260, NEWID(), 1, 'EUR', NULL, NULL, 'Port-aux-Français');
END

-- Liberia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Liberia' AND State = 'Monrovia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Liberia', 'Liberian', '+231', 'LR', 'LBR', 430, NEWID(), 1, 'LRD', NULL, NULL, 'Monrovia');
END
-- Belarus
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Belarus' AND State = 'Minsk')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Belarus', 'Belarusian', '+375', 'BY', 'BLR', 112, NEWID(), 1, 'BYN', NULL, NULL, 'Minsk');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Belarus' AND State = 'Gomel')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Belarus', 'Belarusian', '+375', 'BY', 'BLR', 112, NEWID(), 1, 'BYN', NULL, NULL, 'Gomel');
END

-- French Polynesia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'French Polynesia' AND State = 'Papeete')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'French Polynesia', 'French Polynesian', '+689', 'PF', 'PYF', 258, NEWID(), 1, 'XPF', NULL, NULL, 'Papeete');
END

-- Laos
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Laos' AND State = 'Vientiane')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Laos', 'Laotian', '+856', 'LA', 'LAO', 418, NEWID(), 1, 'LAK', NULL, NULL, 'Vientiane');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Laos' AND State = 'Luang Prabang')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Laos', 'Laotian', '+856', 'LA', 'LAO', 418, NEWID(), 1, 'LAK', NULL, NULL, 'Luang Prabang');
END

-- Jamaica
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jamaica' AND State = 'Kingston')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jamaica', 'Jamaican', '+1-876', 'JM', 'JAM', 388, NEWID(), 1, 'JMD', NULL, NULL, 'Kingston');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jamaica' AND State = 'Montego Bay')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jamaica', 'Jamaican', '+1-876', 'JM', 'JAM', 388, NEWID(), 1, 'JMD', NULL, NULL, 'Montego Bay');
END

-- Netherlands (Kingdom of the)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Netherlands (Kingdom of the)' AND State = 'Amsterdam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Netherlands (Kingdom of the)', 'Dutch', '+31', 'NL', 'NLD', 528, NEWID(), 1, 'EUR', NULL, NULL, 'Amsterdam');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Netherlands (Kingdom of the)' AND State = 'Rotterdam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Netherlands (Kingdom of the)', 'Dutch', '+31', 'NL', 'NLD', 528, NEWID(), 1, 'EUR', NULL, NULL, 'Rotterdam');
END

-- Zimbabwe
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Zimbabwe' AND State = 'Harare')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Zimbabwe', 'Zimbabwean', '+263', 'ZW', 'ZWE', 716, NEWID(), 1, 'ZWD', NULL, NULL, 'Harare');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Zimbabwe' AND State = 'Bulawayo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Zimbabwe', 'Zimbabwean', '+263', 'ZW', 'ZWE', 716, NEWID(), 1, 'ZWD', NULL, NULL, 'Bulawayo');
END

-- Moldova
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Moldova' AND State = 'Chișinău')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Moldova', 'Moldovan', '+373', 'MD', 'MDA', 498, NEWID(), 1, 'MDL', NULL, NULL, 'Chișinău');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Moldova' AND State = 'Bălți')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Moldova', 'Moldovan', '+373', 'MD', 'MDA', 498, NEWID(), 1, 'MDL', NULL, NULL, 'Bălți');
END

-- Serbia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Serbia' AND State = 'Belgrade')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Serbia', 'Serbian', '+381', 'RS', 'SRB', 688, NEWID(), 1, 'RSD', NULL, NULL, 'Belgrade');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Serbia' AND State = 'Novi Sad')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Serbia', 'Serbian', '+381', 'RS', 'SRB', 688, NEWID(), 1, 'RSD', NULL, NULL, 'Novi Sad');
END

-- Congo (the)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Congo (the)' AND State = 'Brazzaville')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Congo (the)', 'Congolese', '+242', 'CG', 'COG', 178, NEWID(), 1, 'CDF', NULL, NULL, 'Brazzaville');
END

-- Tanzania
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tanzania' AND State = 'Dodoma')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tanzania', 'Tanzanian', '+255', 'TZ', 'TZA', 834, NEWID(), 1, 'TZS', NULL, NULL, 'Dodoma');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Tanzania' AND State = 'Dar es Salaam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Tanzania', 'Tanzanian', '+255', 'TZ', 'TZA', 834, NEWID(), 1, 'TZS', NULL, NULL, 'Dar es Salaam');
END

-- Kiribati
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Kiribati' AND State = 'Tarawa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Kiribati', 'I-Kiribati', '+686', 'KI', 'KIR', 296, NEWID(), 1, 'AUD', NULL, NULL, 'Tarawa');
END
-- Insert for Seoul
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Republic of)' AND State = 'Seoul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Republic of)', 'South Korean', '+82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Seoul');
END

-- Insert for Gyeonggi
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea (the Republic of)' AND State = 'Gyeonggi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea (the Republic of)', 'South Korean', '+82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Gyeonggi');
END

-- Insert for Khartoum
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sudan' AND State = 'Khartoum')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sudan', 'Sudanese', '+249', 'SD', 'SDN', 736, NEWID(), 1, 'SDG', NULL, NULL, 'Khartoum');
END

-- Insert for Northern
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sudan' AND State = 'Northern')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sudan', 'Sudanese', '+249', 'SD', 'SDN', 736, NEWID(), 1, 'SDG', NULL, NULL, 'Northern');
END
-- Insert for Vatican City
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Holy See' AND State = 'Vatican City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Holy See', 'Vatican', '+379', 'VA', 'VAT', 336, NEWID(), 1, 'EUR', NULL, NULL, 'Vatican City');
END
-- Insert for Central
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Botswana' AND State = 'Central')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Botswana', 'Botswanan', '+267', 'BW', 'BWA', 72, NEWID(), 1, 'BWP', NULL, NULL, 'Central');
END

-- Insert for North-West
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Botswana' AND State = 'North-West')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Botswana', 'Botswanan', '+267', 'BW', 'BWA', 72, NEWID(), 1, 'BWP', NULL, NULL, 'North-West');
END
-- Insert for Saint George
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Dominica' AND State = 'Saint George')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Dominica', 'Dominican', '+1', 'DM', 'DMA', 212, NEWID(), 1, 'XCD', NULL, NULL, 'Saint George');
END

-- Insert for Saint David
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Dominica' AND State = 'Saint David')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Dominica', 'Dominican', '+1', 'DM', 'DMA', 212, NEWID(), 1, 'XCD', NULL, NULL, 'Saint David');
END
-- Insert for Brunei-Muara
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Brunei' AND State = 'Brunei-Muara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Brunei', 'Bruneian', '+673', 'BN', 'BRN', 96, NEWID(), 1, 'BND', NULL, NULL, 'Brunei-Muara');
END

-- Insert for Belait
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Brunei' AND State = 'Belait')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Brunei', 'Bruneian', '+673', 'BN', 'BRN', 96, NEWID(), 1, 'BND', NULL, NULL, 'Belait');
END
-- Insert for Oranjestad
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Aruba' AND State = 'Oranjestad')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Aruba', 'Aruban', '+297', 'AW', 'ABW', 533, NEWID(), 1, 'AWG', NULL, NULL, 'Oranjestad');
END

-- Insert for San Nicolaas
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Aruba' AND State = 'San Nicolaas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Aruba', 'Aruban', '+297', 'AW', 'ABW', 533, NEWID(), 1, 'AWG', NULL, NULL, 'San Nicolaas');
END
-- Insert for Adamstown
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Pitcairn' AND State = 'Adamstown')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Pitcairn', 'Pitcairn Islander', '+64', 'PN', 'PCN', 612, NEWID(), 1, 'NZD', NULL, NULL, 'Adamstown');
END
-- United Arab Emirates
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United Arab Emirates' AND State = 'Abu Dhabi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United Arab Emirates', 'Emirati', '+971', 'AE', 'ARE', 784, NEWID(), 1, 'AED', NULL, NULL, 'Abu Dhabi');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United Arab Emirates' AND State = 'Dubai')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United Arab Emirates', 'Emirati', '+971', 'AE', 'ARE', 784, NEWID(), 1, 'AED', NULL, NULL, 'Dubai');
END

-- Kyrgyzstan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Kyrgyzstan' AND State = 'Bishkek')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Kyrgyzstan', 'Kyrgyzstani', '+996', 'KG', 'KGZ', 417, NEWID(), 1, 'KGS', NULL, NULL, 'Bishkek');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Kyrgyzstan' AND State = 'Osh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Kyrgyzstan', 'Kyrgyzstani', '+996', 'KG', 'KGZ', 417, NEWID(), 1, 'KGS', NULL, NULL, 'Osh');
END

-- Cuba
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cuba' AND State = 'Havana')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cuba', 'Cuban', '+53', 'CU', 'CUB', 192, NEWID(), 1, 'CUP', NULL, NULL, 'Havana');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cuba' AND State = 'Santiago de Cuba')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cuba', 'Cuban', '+53', 'CU', 'CUB', 192, NEWID(), 1, 'CUP', NULL, NULL, 'Santiago de Cuba');
END

-- Bolivia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bolivia' AND State = 'Sucre')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bolivia', 'Bolivian', '+591', 'BO', 'BOL', 68, NEWID(), 1, 'BOB', NULL, NULL, 'Sucre');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Bolivia' AND State = 'La Paz')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Bolivia', 'Bolivian', '+591', 'BO', 'BOL', 68, NEWID(), 1, 'BOB', NULL, NULL, 'La Paz');
END

-- Belize
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Belize' AND State = 'Belmopan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Belize', 'Belizean', '+501', 'BZ', 'BLZ', 84, NEWID(), 1, 'BZD', NULL, NULL, 'Belmopan');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Belize' AND State = 'San Ignacio')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Belize', 'Belizean', '+501', 'BZ', 'BLZ', 84, NEWID(), 1, 'BZD', NULL, NULL, 'San Ignacio');
END

-- Burkina Faso
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Burkina Faso' AND State = 'Ouagadougou')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Burkina Faso', 'Burkinabe', '+226', 'BF', 'BFA', 854, NEWID(), 1, 'CDF', NULL, NULL, 'Ouagadougou');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Burkina Faso' AND State = 'Bobo-Dioulasso')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Burkina Faso', 'Burkinabe', '+226', 'BF', 'BFA', 854, NEWID(), 1, 'CDF', NULL, NULL, 'Bobo-Dioulasso');
END

-- New Caledonia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'New Caledonia' AND State = 'Nouméa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'New Caledonia', 'New Caledonian', '+687', 'NC', 'NCL', 540, NEWID(), 1, 'XPF', NULL, NULL, 'Nouméa');
END

-- Gabon
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Gabon' AND State = 'Libreville')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Gabon', 'Gabonese', '+241', 'GA', 'GAB', 266, NEWID(), 1, 'GAB', NULL, NULL, 'Libreville');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Gabon' AND State = 'Port-Gentil')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Gabon', 'Gabonese', '+241', 'GA', 'GAB', 266, NEWID(), 1, 'GAB', NULL, NULL, 'Port-Gentil');
END

-- Republic of Ireland
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Republic of Ireland' AND State = 'Dublin')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Republic of Ireland', 'Irish', '+353', 'IE', 'IRL', 372, NEWID(), 1, 'EUR', NULL, NULL, 'Dublin');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Republic of Ireland' AND State = 'Cork')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Republic of Ireland', 'Irish', '+353', 'IE', 'IRL', 372, NEWID(), 1, 'EUR', NULL, NULL, 'Cork');
END
-- Togo
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Togo' AND State = 'Lomé')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Togo', 'Togolese', '+228', 'TG', 'TGO', 768, NEWID(), 1, 'XOF', NULL, NULL, 'Lomé');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Togo' AND State = 'Sokodé')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Togo', 'Togolese', '+228', 'TG', 'TGO', 768, NEWID(), 1, 'XOF', NULL, NULL, 'Sokodé');
END

-- Senegal
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Senegal' AND State = 'Dakar')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Senegal', 'Senegalese', '+221', 'SN', 'SEN', 686, NEWID(), 1, 'CFA', NULL, NULL, 'Dakar');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Senegal' AND State = 'Saint-Louis')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Senegal', 'Senegalese', '+221', 'SN', 'SEN', 686, NEWID(), 1, 'CFA', NULL, NULL, 'Saint-Louis');
END

-- Azerbaijan
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Azerbaijan' AND State = 'Baku')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Azerbaijan', 'Azerbaijani', '+994', 'AZ', 'AZE', 31, NEWID(), 1, 'AZN', NULL, NULL, 'Baku');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Azerbaijan' AND State = 'Ganja')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Azerbaijan', 'Azerbaijani', '+994', 'AZ', 'AZE', 31, NEWID(), 1, 'AZN', NULL, NULL, 'Ganja');
END

-- Moldova (the Republic of)
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Moldova (the Republic of)' AND State = 'Chișinău')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Moldova (the Republic of)', 'Moldovan', '+373', 'MD', 'MDA', 498, NEWID(), 1, 'MDL', NULL, NULL, 'Chișinău');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Moldova (the Republic of)' AND State = 'Bălți')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Moldova (the Republic of)', 'Moldovan', '+373', 'MD', 'MDA', 498, NEWID(), 1, 'MDL', NULL, NULL, 'Bălți');
END

-- Iran
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Iran' AND State = 'Tehran')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Iran', 'Iranian', '+98', 'IR', 'IRN', 364, NEWID(), 1, 'IRR', NULL, NULL, 'Tehran');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Iran' AND State = 'Isfahan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Iran', 'Iranian', '+98', 'IR', 'IRN', 364, NEWID(), 1, 'IRR', NULL, NULL, 'Isfahan');
END

-- Angola
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Angola' AND State = 'Luanda')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Angola', 'Angolan', '+244', 'AO', 'AGO', 24, NEWID(), 1, 'AOA', NULL, NULL, 'Luanda');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Angola' AND State = 'Benguela')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Angola', 'Angolan', '+244', 'AO', 'AGO', 24, NEWID(), 1, 'AOA', NULL, NULL, 'Benguela');
END

-- Haiti
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Haiti' AND State = 'Port-au-Prince')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Haiti', 'Haitian', '+509', 'HT', 'HTI', 332, NEWID(), 1, 'HTG', NULL, NULL, 'Port-au-Prince');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Haiti' AND State = 'Cap-Haïtien')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Haiti', 'Haitian', '+509', 'HT', 'HTI', 332, NEWID(), 1, 'HTG', NULL, NULL, 'Cap-Haïtien');
END

-- Micronesia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Micronesia' AND State = 'Palikir')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Micronesia', 'Micronesian', '+691', 'FM', 'FSM', 583, NEWID(), 1, 'USD', NULL, NULL, 'Palikir');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Micronesia' AND State = 'Kolonia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Micronesia', 'Micronesian', '+691', 'FM', 'FSM', 583, NEWID(), 1, 'USD', NULL, NULL, 'Kolonia');
END

-- North Korea
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'North Korea' AND State = 'Pyongyang')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'North Korea', 'North Korean', '+850', 'KP', 'PRK', 408, NEWID(), 1, 'KPW', NULL, NULL, 'Pyongyang');
END

-- Greece
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Greece' AND State = 'Athens')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Greece', 'Greek', '+30', 'GR', 'GRC', 300, NEWID(), 1, 'EUR', NULL, NULL, 'Athens');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Greece' AND State = 'Thessaloniki')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Greece', 'Greek', '+30', 'GR', 'GRC', 300, NEWID(), 1, 'EUR', NULL, NULL, 'Thessaloniki');
END

-- Luxembourg
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Luxembourg' AND State = 'Luxembourg City')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Luxembourg', 'Luxembourgish', '+352', 'LU', 'LUX', 442, NEWID(), 1, 'EUR', NULL, NULL, 'Luxembourg City');
END

-- Yemen
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Yemen' AND State = 'Aden')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Yemen', 'Yemeni', '+967', 'YE', 'YEM', 887, NEWID(), 1, 'YER', NULL, NULL, 'Aden');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Yemen' AND State = 'Sana''a')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Yemen', 'Yemeni', '+967', 'YE', 'YEM', 887, NEWID(), 1, 'YER', NULL, NULL, 'Sana''a');
END

-- Portugal
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Portugal' AND State = 'Lisbon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Portugal', 'Portuguese', '+351', 'PT', 'PRT', 620, NEWID(), 1, 'EUR', NULL, NULL, 'Lisbon');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Portugal' AND State = 'Porto')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Portugal', 'Portuguese', '+351', 'PT', 'PRT', 620, NEWID(), 1, 'EUR', NULL, NULL, 'Porto');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Portugal' AND State = 'Braga')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Portugal', 'Portuguese', '+351', 'PT', 'PRT', 620, NEWID(), 1, 'EUR', NULL, NULL, 'Braga');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Portugal' AND State = 'Aveiro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Portugal', 'Portuguese', '+351', 'PT', 'PRT', 620, NEWID(), 1, 'EUR', NULL, NULL, 'Aveiro');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Portugal' AND State = 'Funchal')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Portugal', 'Portuguese', '+351', 'PT', 'PRT', 620, NEWID(), 1, 'EUR', NULL, NULL, 'Funchal');
END


-- Honduras
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Honduras' AND State = 'Francisco Morazan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Honduras', 'Honduran', '+504', 'HN', 'HND', 340, NEWID(), 1, 'HNL', NULL, NULL, 'Francisco Morazan');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Honduras' AND State = 'Cortes')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Honduras', 'Honduran', '+504', 'HN', 'HND', 340, NEWID(), 1, 'HNL', NULL, NULL, 'Cortes');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Honduras' AND State = 'Atlantida')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Honduras', 'Honduran', '+504', 'HN', 'HND', 340, NEWID(), 1, 'HNL', NULL, NULL, 'Atlantida');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Honduras' AND State = 'Choluteca')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Honduras', 'Honduran', '+504', 'HN', 'HND', 340, NEWID(), 1, 'HNL', NULL, NULL, 'Choluteca');
END
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Honduras' AND State = 'Intibuca')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Honduras', 'Honduran', '+504', 'HN', 'HND', 340, NEWID(), 1, 'HNL', NULL, NULL, 'Intibuca');
END



-- TIMOR-LESTE
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Aileu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Aileu');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Ainaro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Ainaro');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Baucau')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Baucau');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Bobonaro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Bobonaro');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Covalima')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Covalima');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Dili')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Dili');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Ermera')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Ermera');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Lautem')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Lautem');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Liquica')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Liquica');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Manatuto')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Manatuto');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Timor-Leste' AND State = 'Manufahi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Timor-Leste', 'Timorese', '+670', 'TL', 'TLS', 626, NEWID(), 1, 'USD', NULL, NULL, 'Manufahi');
END

-- JERSEY
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Saint Helier')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Saint Helier');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Saint Brelade')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Saint Brelade');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Saint Clement')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Saint Clement');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Saint Lawrence')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Saint Lawrence');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Saint Martin')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Saint Martin');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Saint Ouen')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Saint Ouen');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Saint Peter')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Saint Peter');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Saint Saviour')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Saint Saviour');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Grouville')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Grouville');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Jersey' AND State = 'Trinity')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Jersey', 'Jersey', '+44', 'JE', 'JEY', 832, NEWID(), 1, 'GBP', NULL, NULL, 'Trinity');
END
-- CAYMAN ISLANDS
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cayman Islands' AND State = 'Grand Cayman')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cayman Islands', 'Caymanian', '+1345', 'KY', 'CYM', 136, NEWID(), 1, 'KYD', NULL, NULL, 'Grand Cayman');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cayman Islands' AND State = 'Cayman Brac')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cayman Islands', 'Caymanian', '+1345', 'KY', 'CYM', 136, NEWID(), 1, 'KYD', NULL, NULL, 'Cayman Brac');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Cayman Islands' AND State = 'Little Cayman')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Cayman Islands', 'Caymanian', '+1345', 'KY', 'CYM', 136, NEWID(), 1, 'KYD', NULL, NULL, 'Little Cayman');
END
-- THE BAHAMAS
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'New Providence')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'New Providence');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'Grand Bahama')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Grand Bahama');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'Abaco Islands')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Abaco Islands');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'Andros Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Andros Island');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'Eleuthera')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Eleuthera');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'Cat Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Cat Island');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'Exuma')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Exuma');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'Long Island')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Long Island');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'San Salvador')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'San Salvador');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Bahamas' AND State = 'Acklins')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Bahamas', 'Bahamian', '+1242', 'BS', 'BHS', 44, NEWID(), 1, 'BSD', NULL, NULL, 'Acklins');
END
-- MARSHALL ISLANDS
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Majuro')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Majuro');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Kwajalein')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Kwajalein');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Arno')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Arno');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Jaluit')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Jaluit');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Maloelap')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Maloelap');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Wotje')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Wotje');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Likiep')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Likiep');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Ailuk')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Ailuk');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Mejit')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Mejit');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Marshall Islands' AND State = 'Namdrik')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Marshall Islands', 'Marshallese', '+692', 'MH', 'MHL', 584, NEWID(), 1, 'USD', NULL, NULL, 'Namdrik');
END
-- ANTIGUA AND BARBUDA
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antigua and Barbuda' AND State = 'Saint George')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antigua and Barbuda', 'Antiguan/Barbudan', '+1268', 'AG', 'ATG', 28, NEWID(), 1, 'XCD', NULL, NULL, 'Saint George');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antigua and Barbuda' AND State = 'Saint John')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antigua and Barbuda', 'Antiguan/Barbudan', '+1268', 'AG', 'ATG', 28, NEWID(), 1, 'XCD', NULL, NULL, 'Saint John');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antigua and Barbuda' AND State = 'Saint Mary')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antigua and Barbuda', 'Antiguan/Barbudan', '+1268', 'AG', 'ATG', 28, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Mary');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antigua and Barbuda' AND State = 'Saint Paul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antigua and Barbuda', 'Antiguan/Barbudan', '+1268', 'AG', 'ATG', 28, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Paul');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antigua and Barbuda' AND State = 'Saint Peter')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antigua and Barbuda', 'Antiguan/Barbudan', '+1268', 'AG', 'ATG', 28, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Peter');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antigua and Barbuda' AND State = 'Saint Philip')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antigua and Barbuda', 'Antiguan/Barbudan', '+1268', 'AG', 'ATG', 28, NEWID(), 1, 'XCD', NULL, NULL, 'Saint Philip');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antigua and Barbuda' AND State = 'Barbuda')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antigua and Barbuda', 'Antiguan/Barbudan', '+1268', 'AG', 'ATG', 28, NEWID(), 1, 'XCD', NULL, NULL, 'Barbuda');
END

IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Antigua and Barbuda' AND State = 'Redonda')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Antigua and Barbuda', 'Antiguan/Barbudan', '+1268', 'AG', 'ATG', 28, NEWID(), 1, 'XCD', NULL, NULL, 'Redonda');
END
-- Insert for Bavaria
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Germany' AND State = 'Bavaria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Germany', 'German', '49', 'DE', 'DEU', 276, NEWID(), 1, 'EUR', NULL, NULL, 'Bavaria');  
END

-- Insert for Berlin
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Germany' AND State = 'Berlin')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Germany', 'German', '49', 'DE', 'DEU', 276, NEWID(), 1, 'EUR', NULL, NULL, 'Berlin');  
END

-- Insert for Hamburg
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Germany' AND State = 'Hamburg')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Germany', 'German', '49', 'DE', 'DEU', 276, NEWID(), 1, 'EUR', NULL, NULL, 'Hamburg');  
END

-- Insert for Hesse
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Germany' AND State = 'Hesse')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Germany', 'German', '49', 'DE', 'DEU', 276, NEWID(), 1, 'EUR', NULL, NULL, 'Hesse');  
END

-- Insert for North Rhine-Westphalia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Germany' AND State = 'North Rhine-Westphalia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Germany', 'German', '49', 'DE', 'DEU', 276, NEWID(), 1, 'EUR', NULL, NULL, 'North Rhine-Westphalia');  
END




-- Insert for New South Wales
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Australia' AND State = 'New South Wales')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Australia', 'Australian', '61', 'AU', 'AUS', 36, NEWID(), 1, 'AUD', NULL, NULL, 'New South Wales');  
END

-- Insert for Victoria
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Australia' AND State = 'Victoria')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Australia', 'Australian', '61', 'AU', 'AUS', 36, NEWID(), 1, 'AUD', NULL, NULL, 'Victoria');  
END

-- Insert for Queensland
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Australia' AND State = 'Queensland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Australia', 'Australian', '61', 'AU', 'AUS', 36, NEWID(), 1, 'AUD', NULL, NULL, 'Queensland');  
END

-- Insert for Western Australia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Australia' AND State = 'Western Australia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Australia', 'Australian', '61', 'AU', 'AUS', 36, NEWID(), 1, 'AUD', NULL, NULL, 'Western Australia');  
END

-- Insert for South Australia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Australia' AND State = 'South Australia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Australia', 'Australian', '61', 'AU', 'AUS', 36, NEWID(), 1, 'AUD', NULL, NULL, 'South Australia');  
END




-- Insert for Ontario
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Canada' AND State = 'Ontario')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Canada', 'Canadian', '1', 'CA', 'CAN', 124, NEWID(), 1, 'CAD', NULL, NULL, 'Ontario');  
END

-- Insert for Quebec
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Canada' AND State = 'Quebec')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Canada', 'Canadian', '1', 'CA', 'CAN', 124, NEWID(), 1, 'CAD', NULL, NULL, 'Quebec');  
END

-- Insert for British Columbia
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Canada' AND State = 'British Columbia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Canada', 'Canadian', '1', 'CA', 'CAN', 124, NEWID(), 1, 'CAD', NULL, NULL, 'British Columbia');  
END

-- Insert for Alberta
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Canada' AND State = 'Alberta')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Canada', 'Canadian', '1', 'CA', 'CAN', 124, NEWID(), 1, 'CAD', NULL, NULL, 'Alberta');  
END



-- Insert for California
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States of America' AND State = 'California')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States of America', 'American', '1', 'US', 'USA', 840, NEWID(), 1, 'USD', NULL, NULL, 'California');  
END

-- Insert for Texas
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States of America' AND State = 'Texas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States of America', 'American', '1', 'US', 'USA', 840, NEWID(), 1, 'USD', NULL, NULL, 'Texas');  
END

-- Insert for New York
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States of America' AND State = 'New York')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States of America', 'American', '1', 'US', 'USA', 840, NEWID(), 1, 'USD', NULL, NULL, 'New York');  
END

-- Insert for Florida
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States of America' AND State = 'Florida')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States of America', 'American', '1', 'US', 'USA', 840, NEWID(), 1, 'USD', NULL, NULL, 'Florida');  
END

-- Insert for Illinois
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'United States of America' AND State = 'Illinois')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'United States of America', 'American', '1', 'US', 'USA', 840, NEWID(), 1, 'USD', NULL, NULL, 'Illinois');  
END


-- Insert Gauteng if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Africa' AND State = 'Gauteng')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Africa', 'South African', '27', 'ZA', 'ZAF', 710, NEWID(), 1, 'ZAR', NULL, NULL, 'Gauteng');  
END

-- Insert KwaZulu-Natal if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Africa' AND State = 'KwaZulu-Natal')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Africa', 'South African', '27', 'ZA', 'ZAF', 710, NEWID(), 1, 'ZAR', NULL, NULL, 'KwaZulu-Natal');  
END

-- Insert Western Cape if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Africa' AND State = 'Western Cape')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Africa', 'South African', '27', 'ZA', 'ZAF', 710, NEWID(), 1, 'ZAR', NULL, NULL, 'Western Cape');  
END

-- Insert Eastern Cape if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Africa' AND State = 'Eastern Cape')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Africa', 'South African', '27', 'ZA', 'ZAF', 710, NEWID(), 1, 'ZAR', NULL, NULL, 'Eastern Cape');  
END

-- Insert Limpopo if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Africa' AND State = 'Limpopo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Africa', 'South African', '27', 'ZA', 'ZAF', 710, NEWID(), 1, 'ZAR', NULL, NULL, 'Limpopo');  
END

-- Insert Mpumalanga if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Africa' AND State = 'Mpumalanga')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Africa', 'South African', '27', 'ZA', 'ZAF', 710, NEWID(), 1, 'ZAR', NULL, NULL, 'Mpumalanga');  
END

-- Insert North West if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Africa' AND State = 'North West')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Africa', 'South African', '27', 'ZA', 'ZAF', 710, NEWID(), 1, 'ZAR', NULL, NULL, 'North West');  
END

-- Insert Free State if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Africa' AND State = 'Free State')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Africa', 'South African', '27', 'ZA', 'ZAF', 710, NEWID(), 1, 'ZAR', NULL, NULL, 'Free State');  
END

-- Insert Northern Cape if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'South Africa' AND State = 'Northern Cape')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'South Africa', 'South African', '27', 'ZA', 'ZAF', 710, NEWID(), 1, 'ZAR', NULL, NULL, 'Northern Cape');  
END





-- Insert Uusimaa if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Uusimaa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Uusimaa');  
END

-- Insert Varsinais-Suomi if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Varsinais-Suomi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Varsinais-Suomi');  
END

-- Insert Satakunta if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Satakunta')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Satakunta');  
END

-- Insert Kanta-Häme if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Kanta-Häme')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Kanta-Häme');  
END

-- Insert Pirkanmaa if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Pirkanmaa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Pirkanmaa');  
END

-- Insert Päijät-Häme if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Päijät-Häme')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Päijät-Häme');  
END

-- Insert Kymenlaakso if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Kymenlaakso')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Kymenlaakso');  
END

-- Insert South Karelia if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'South Karelia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'South Karelia');  
END

-- Insert Etelä-Savo if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Etelä-Savo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Etelä-Savo');  
END

-- Insert Pohjois-Savo if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Pohjois-Savo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Pohjois-Savo');  
END

-- Insert North Karelia if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'North Karelia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'North Karelia');  
END

-- Insert Central Finland if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Central Finland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Central Finland');  
END

-- Insert South Ostrobothnia if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'South Ostrobothnia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'South Ostrobothnia');  
END

-- Insert Ostrobothnia if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Ostrobothnia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Ostrobothnia');  
END

-- Insert Central Ostrobothnia if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Finland' AND State = 'Central Ostrobothnia')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Finland', 'Finnish', '358', 'FI', 'FIN', 246, NEWID(), 1, 'EUR', NULL, NULL, 'Central Ostrobothnia');  
END



-- Insert Harju County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Harju County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Harju County');  
END

-- Insert Hiiu County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Hiiu County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Hiiu County');  
END

-- Insert Ida-Viru County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Ida-Viru County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Ida-Viru County');  
END

-- Insert Jõgeva County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Jõgeva County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Jõgeva County');  
END

-- Insert Järva County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Järva County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Järva County');  
END

-- Insert Lääne County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Lääne County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Lääne County');  
END

-- Insert Lääne-Viru County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Lääne-Viru County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Lääne-Viru County');  
END

-- Insert Põlva County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Põlva County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Põlva County');  
END

-- Insert Pärnu County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Pärnu County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Pärnu County');  
END

-- Insert Rapla County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Rapla County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Rapla County');  
END

-- Insert Saare County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Saare County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Saare County');  
END

-- Insert Tartu County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Tartu County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Tartu County');  
END

-- Insert Valga County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Valga County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Valga County');  
END

-- Insert Viljandi County if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Estonia' AND State = 'Viljandi County')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Estonia', 'Estonian', '372', 'EE', 'EST', 233, NEWID(), 1, 'EUR', NULL, NULL, 'Viljandi County');  
END


-- Insert Tindouf if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sahrawi Arab Democratic Republic' AND State = 'Tindouf')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sahrawi Arab Democratic Republic', 'Sahrawi', '', '', '', 0, NEWID(), 2, 'DZD', NULL, NULL, 'Tindouf');  
END

-- Insert Auserd if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sahrawi Arab Democratic Republic' AND State = 'Auserd')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sahrawi Arab Democratic Republic', 'Sahrawi', '', '', '', 0, NEWID(), 2, 'DZD', NULL, NULL, 'Auserd');  
END

-- Insert Bojador if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sahrawi Arab Democratic Republic' AND State = 'Bojador')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sahrawi Arab Democratic Republic', 'Sahrawi', '', '', '', 0, NEWID(), 2, 'DZD', NULL, NULL, 'Bojador');  
END

-- Insert Dakhla if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sahrawi Arab Democratic Republic' AND State = 'Dakhla')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sahrawi Arab Democratic Republic', 'Sahrawi', '', '', '', 0, NEWID(), 2, 'DZD', NULL, NULL, 'Dakhla');  
END

-- Insert El Aaiún if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sahrawi Arab Democratic Republic' AND State = 'El Aaiún')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sahrawi Arab Democratic Republic', 'Sahrawi', '', '', '', 0, NEWID(), 2, 'DZD', NULL, NULL, 'El Aaiún');  
END

-- Insert Smara if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sahrawi Arab Democratic Republic' AND State = 'Smara')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sahrawi Arab Democratic Republic', 'Sahrawi', '', '', '', 0, NEWID(), 2, 'DZD', NULL, NULL, 'Smara');  
END

-- Insert Laayoune if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Sahrawi Arab Democratic Republic' AND State = 'Laayoune')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Sahrawi Arab Democratic Republic', 'Sahrawi', '', '', '', 0, NEWID(), 2, 'DZD', NULL, NULL, 'Laayoune');  
END




-- Insert Bangui if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Bangui')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Bangui');  
END

-- Insert Bamingui-Bangoran if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Bamingui-Bangoran')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Bamingui-Bangoran');  
END

-- Insert Bangassou if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Bangassou')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Bangassou');  
END

-- Insert Basse-Kotto if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Basse-Kotto')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Basse-Kotto');  
END

-- Insert Haute-Kotto if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Haute-Kotto')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Haute-Kotto');  
END

-- Insert Haut-Mbomou if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Haut-Mbomou')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Haut-Mbomou');  
END

-- Insert Kémo if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Kémo')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Kémo');  
END

-- Insert Lobaye if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Lobaye')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Lobaye');  
END

-- Insert Mambéré-Kadéï if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Mambéré-Kadéï')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Mambéré-Kadéï');  
END

-- Insert Mbomou if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Mbomou')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Mbomou');  
END

-- Insert Nana-Mambéré if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Central African Republic' AND State = 'Nana-Mambéré')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Central African Republic', 'Central African', '236', 'CF', 'CAF', 140, NEWID(), 1, 'XAF', NULL, NULL, 'Nana-Mambéré');  
END



-- Insert Moscow if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Moscow')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Moscow');  
END

-- Insert Saint Petersburg if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Saint Petersburg')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Saint Petersburg');  
END

-- Insert Altai Republic if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Altai Republic')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Altai Republic');  
END

-- Insert Bashkortostan if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Bashkortostan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Bashkortostan');  
END

-- Insert Belgorod Oblast if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Belgorod Oblast')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Belgorod Oblast');  
END

-- Insert Bryansk Oblast if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Bryansk Oblast')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Bryansk Oblast');  
END

-- Insert Chelyabinsk Oblast if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Chelyabinsk Oblast')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Chelyabinsk Oblast');  
END

-- Insert Chukchi Autonomous Okrug if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Chukchi Autonomous Okrug')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Chukchi Autonomous Okrug');  
END

-- Insert Chuvash Republic if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Chuvash Republic')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Chuvash Republic');  
END

-- Insert Dagestan if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Russian Federation (the)' AND State = 'Dagestan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Russian Federation (the)', 'Russian', '7', 'RU', 'RUS', 643, NEWID(), 1, NULL, NULL, NULL, 'Dagestan');  
END





-- Insert Guatemala if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Guatemala')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Guatemala');  
END

-- Insert Baja Verapaz if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Baja Verapaz')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Baja Verapaz');  
END

-- Insert Chimaltenango if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Chimaltenango')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Chimaltenango');  
END

-- Insert Escuintla if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Escuintla')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Escuintla');  
END

-- Insert Huehuetenango if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Huehuetenango')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Huehuetenango');  
END

-- Insert Izabal if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Izabal')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Izabal');  
END

-- Insert Jalapa if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Jalapa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Jalapa');  
END

-- Insert Jutiapa if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Jutiapa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Jutiapa');  
END

-- Insert Petén if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Petén')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Petén');  
END

-- Insert Quetzaltenango if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Quetzaltenango')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Quetzaltenango');  
END

-- Insert Quiché if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Quiché')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Quiché');  
END

-- Insert Retalhuleu if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Retalhuleu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Retalhuleu');  
END

-- Insert Sacatepéquez if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Guatemala' AND State = 'Sacatepéquez')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Guatemala', 'Guatemalan', '502', 'GT', 'GTM', 320, NEWID(), 1, 'GTQ', NULL, NULL, 'Sacatepéquez');  
END











-- Insert Banjul if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Gambia' AND State = 'Banjul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Gambia', 'Gambian', '220', 'GM', 'GMB', 270, NEWID(), 1, 'GMD', NULL, NULL, 'Banjul');  
END

-- Insert Kanifing if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Gambia' AND State = 'Kanifing')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Gambia', 'Gambian', '220', 'GM', 'GMB', 270, NEWID(), 1, 'GMD', NULL, NULL, 'Kanifing');  
END

-- Insert Kerewan if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Gambia' AND State = 'Kerewan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Gambia', 'Gambian', '220', 'GM', 'GMB', 270, NEWID(), 1, 'GMD', NULL, NULL, 'Kerewan');  
END

-- Insert Mansa Konko if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Gambia' AND State = 'Mansa Konko')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Gambia', 'Gambian', '220', 'GM', 'GMB', 270, NEWID(), 1, 'GMD', NULL, NULL, 'Mansa Konko');  
END

-- Insert Basse if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Gambia' AND State = 'Basse')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Gambia', 'Gambian', '220', 'GM', 'GMB', 270, NEWID(), 1, 'GMD', NULL, NULL, 'Basse');  
END

-- Insert Brikama if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'The Gambia' AND State = 'Brikama')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'The Gambia', 'Gambian', '220', 'GM', 'GMB', 270, NEWID(), 1, 'GMD', NULL, NULL, 'Brikama');  
END









-- Insert Riga if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Latvia' AND State = 'Riga')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Latvia', 'Latvian', '371', 'LV', 'LVA', 428, NEWID(), 1, 'EUR', NULL, NULL, 'Riga');  
END

-- Insert Jurmala if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Latvia' AND State = 'Jurmala')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Latvia', 'Latvian', '371', 'LV', 'LVA', 428, NEWID(), 1, 'EUR', NULL, NULL, 'Jurmala');  
END

-- Insert Vidzeme if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Latvia' AND State = 'Vidzeme')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Latvia', 'Latvian', '371', 'LV', 'LVA', 428, NEWID(), 1, 'EUR', NULL, NULL, 'Vidzeme');  
END

-- Insert Kurzeme if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Latvia' AND State = 'Kurzeme')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Latvia', 'Latvian', '371', 'LV', 'LVA', 428, NEWID(), 1, 'EUR', NULL, NULL, 'Kurzeme');  
END

-- Insert Latgale if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Latvia' AND State = 'Latgale')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Latvia', 'Latvian', '371', 'LV', 'LVA', 428, NEWID(), 1, 'EUR', NULL, NULL, 'Latgale');  
END

-- Insert Zemgale if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Latvia' AND State = 'Zemgale')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Latvia', 'Latvian', '371', 'LV', 'LVA', 428, NEWID(), 1, 'EUR', NULL, NULL, 'Zemgale');  
END

-- Insert Vidzeme if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Latvia' AND State = 'Vidzeme')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Latvia', 'Latvian', '371', 'LV', 'LVA', 428, NEWID(), 1, 'EUR', NULL, NULL, 'Vidzeme');  
END




-- Insert Seoul if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Seoul')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Seoul');  
END

-- Insert Busan if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Busan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Busan');  
END

-- Insert Daegu if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Daegu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Daegu');  
END

-- Insert Incheon if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Incheon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Incheon');  
END

-- Insert Gwangju if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Gwangju')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Gwangju');  
END

-- Insert Daejeon if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Daejeon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Daejeon');  
END

-- Insert Ulsan if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Ulsan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Ulsan');  
END

-- Insert Gyeonggi if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Gyeonggi')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Gyeonggi');  
END

-- Insert Gangwon if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Gangwon')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Gangwon');  
END

-- Insert Chungcheongbuk if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Chungcheongbuk')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Chungcheongbuk');  
END

-- Insert Chungcheongnam if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Chungcheongnam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Chungcheongnam');  
END

-- Insert Jeollabuk if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Jeollabuk')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Jeollabuk');  
END

-- Insert Jeollanam if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Jeollanam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Jeollanam');  
END

-- Insert Gyeongsangbuk if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Gyeongsangbuk')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Gyeongsangbuk');  
END

-- Insert Gyeongsangnam if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Gyeongsangnam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Gyeongsangnam');  
END

-- Insert Jeju if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Korea, South' AND State = 'Jeju')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Korea, South', 'South Korean', '82', 'KR', 'KOR', 410, NEWID(), 1, 'KRW', NULL, NULL, 'Jeju');  
END




-- Insert Vilnius if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Vilnius')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Vilnius');  
END

-- Insert Kaunas if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Kaunas')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Kaunas');  
END

-- Insert Klaipėda if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Klaipėda')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Klaipėda');  
END

-- Insert Šiauliai if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Šiauliai')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Šiauliai');  
END

-- Insert Panevėžys if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Panevėžys')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Panevėžys');  
END

-- Insert Alytus if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Alytus')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Alytus');  
END

-- Insert Marijampolė if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Marijampolė')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Marijampolė');  
END

-- Insert Tauragė if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Tauragė')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Tauragė');  
END

-- Insert Telšiai if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Telšiai')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Telšiai');  
END

-- Insert Utena if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Lithuania' AND State = 'Utena')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Lithuania', 'Lithuanian', '370', 'LT', 'LTU', 440, NEWID(), 1, 'EUR', NULL, NULL, 'Utena');  
END





IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Greenland' AND State = 'Qeqqata')
BEGIN
 INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Greenland', 'Greenlander', '299', 'GL', 'GRL', 304, NEWID(), 1, 'DKK', NULL, NULL, 'Qeqertalik');  
END

-- Insert Qeqqata if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Greenland' AND State = 'Qeqqata')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Greenland', 'Greenlander', '299', 'GL', 'GRL', 304, NEWID(), 1, 'DKK', NULL, NULL, 'Qeqqata');  
END

-- Insert Kujalleq if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Greenland' AND State = 'Kujalleq')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Greenland', 'Greenlander', '299', 'GL', 'GRL', 304, NEWID(), 1, 'DKK', NULL, NULL, 'Kujalleq');  
END

-- Insert Kangaatsiaq if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Greenland' AND State = 'Kangaatsiaq')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Greenland', 'Greenlander', '299', 'GL', 'GRL', 304, NEWID(), 1, 'DKK', NULL, NULL, 'Kangaatsiaq');  
END

-- Insert Avannaata if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'Greenland' AND State = 'Avannaata')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'Greenland', 'Greenlander', '299', 'GL', 'GRL', 304, NEWID(), 1, 'DKK', NULL, NULL, 'Avannaata');  
END


-- Insert Andhra Pradesh if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Andhra Pradesh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Andhra Pradesh');  
END

-- Insert Arunachal Pradesh if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Arunachal Pradesh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Arunachal Pradesh');  
END

-- Insert Assam if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Assam')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Assam');  
END

-- Insert Bihar if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Bihar')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Bihar');  
END

-- Insert Chhattisgarh if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Chhattisgarh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Chhattisgarh');  
END

-- Insert Goa if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Goa')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Goa');  
END

-- Insert Gujarat if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Gujarat')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Gujarat');  
END

-- Insert Haryana if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Haryana')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Haryana');  
END

-- Insert Himachal Pradesh if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Himachal Pradesh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Himachal Pradesh');  
END

-- Insert Jharkhand if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Jharkhand')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Jharkhand');  
END

-- Insert Karnataka if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Karnataka')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Karnataka');  
END

-- Insert Kerala if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Kerala')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Kerala');  
END

-- Insert Madhya Pradesh if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Madhya Pradesh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Madhya Pradesh');  
END

-- Insert Maharashtra if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Maharashtra')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Maharashtra');  
END

-- Insert Manipur if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Manipur')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Manipur');  
END

-- Insert Meghalaya if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Meghalaya')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Meghalaya');  
END

-- Insert Mizoram if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Mizoram')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Mizoram');  
END

-- Insert Nagaland if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Nagaland')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Nagaland');  
END

-- Insert Odisha if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Odisha')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Odisha');  
END

-- Insert Punjab if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Punjab')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Punjab');  
END

-- Insert Rajasthan if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Rajasthan')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Rajasthan');  
END

-- Insert Sikkim if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Sikkim')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Sikkim');  
END

-- Insert Tamil Nadu if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Tamil Nadu')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Tamil Nadu');  
END

-- Insert Telangana if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Telangana')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Telangana');  
END

-- Insert Tripura if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Tripura')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Tripura');  
END

-- Insert Uttar Pradesh if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Uttar Pradesh')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Uttar Pradesh');  
END

-- Insert Uttarakhand if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'Uttarakhand')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'Uttarakhand');  
END

-- Insert West Bengal if it does not exist
IF NOT EXISTS (SELECT * FROM Common.Countries WHERE Name = 'India' AND State = 'West Bengal')
BEGIN
    INSERT INTO Common.Countries (Id, Name, Nationality, MobileCode, IsoTwo, IsoThree, IsoNumber, CountryRefId, Status, MestaCurrencySupport, RequiredDocumentType, FlagUrl, State)
    VALUES (NEWID(), 'India', 'Indian', '91', 'IN', 'IND', 356, NEWID(), 1, 'INR', NULL, NULL, 'West Bengal');  
END






UPDATE Common.Countries SET MobileCode = '+680' WHERE name='Palau';
UPDATE Common.Countries SET MobileCode = '+974' WHERE name='Qatar';


UPDATE Common.Countries SET MobileCode = '+55' WHERE name='Brazil';
UPDATE Common.Countries SET MobileCode = '+591' WHERE name='Bolivia';
UPDATE Common.Countries SET MobileCode = '+501' WHERE name='Belize';
UPDATE Common.Countries SET MobileCode = '+226' WHERE name='Burkina Faso';
UPDATE Common.Countries SET MobileCode = '+687' WHERE name='New Caledonia';
UPDATE Common.Countries SET MobileCode = '+241' WHERE name='Gabon';
UPDATE Common.Countries SET MobileCode = '+353' WHERE name='Republic of Ireland';
UPDATE Common.Countries SET MobileCode = '+228' WHERE name='Togo';
UPDATE Common.Countries SET MobileCode = '+221' WHERE name='Senegal';
UPDATE Common.Countries SET MobileCode = '+994' WHERE name='Azerbaijan';
UPDATE Common.Countries SET MobileCode = '+98' WHERE name='Iran';
UPDATE Common.Countries SET MobileCode = '+244' WHERE name='Angola';
UPDATE Common.Countries SET MobileCode = '+509' WHERE name='Haiti';
UPDATE Common.Countries SET MobileCode = '+691' WHERE name='Micronesia';
UPDATE Common.Countries SET MobileCode = '+30' WHERE name='Greece';
UPDATE Common.Countries SET MobileCode = '+81' WHERE name='Japan';

UPDATE Common.Countries SET MobileCode = '+31' WHERE nationality='Dutch';
UPDATE Common.Countries SET MobileCode = '+263' WHERE nationality='Zimbabwean';
UPDATE Common.Countries SET MobileCode = '+373' WHERE nationality='Moldovan';
UPDATE Common.Countries SET MobileCode = '+381' WHERE nationality='Serbian';
UPDATE Common.Countries SET MobileCode = '+686' WHERE nationality='I-Kiribati';
UPDATE Common.Countries SET MobileCode = '+872' WHERE nationality='Pitcairn Islander';
UPDATE Common.Countries SET MobileCode = '+673' WHERE nationality='Bruneian';
UPDATE Common.Countries SET MobileCode = '+66' WHERE nationality='Thai';
UPDATE Common.Countries SET MobileCode = '+267' WHERE nationality='Botswanan';
UPDATE Common.Countries SET MobileCode = '+60' WHERE nationality='Malaysian';
UPDATE Common.Countries SET MobileCode = '+379' WHERE nationality='Vatican citizen';
UPDATE Common.Countries SET MobileCode = '+971' WHERE nationality='Emirati';
UPDATE Common.Countries SET MobileCode = '+996' WHERE nationality='Kyrgyz';
UPDATE Common.Countries SET MobileCode = '+53' WHERE nationality='Cuban';
UPDATE Common.Countries SET MobileCode = '+382' WHERE name='Montenegro';
UPDATE Common.Countries SET MobileCode = '+291' WHERE name='Eritrea';
UPDATE Common.Countries SET MobileCode = '+676' WHERE name='Tonga';
UPDATE Common.Countries SET MobileCode = '+235' WHERE name='Chad';
UPDATE Common.Countries SET MobileCode = '+1-758' WHERE name='Saint Lucia';
UPDATE Common.Countries SET MobileCode = '+44' WHERE name='Isle of Man';
UPDATE Common.Countries SET MobileCode = '+262' WHERE name='French Southern and Antarctic Lands';
UPDATE Common.Countries SET MobileCode = '+231' WHERE name='Liberia';
UPDATE Common.Countries SET MobileCode = '+375' WHERE name='Belarus';
UPDATE Common.Countries SET MobileCode = '+689' WHERE name='French Polynesia';
UPDATE Common.Countries SET MobileCode = '+856' WHERE name='Laos';
UPDATE Common.Countries SET MobileCode = '+62' WHERE name='Indonesia';
UPDATE Common.Countries SET MobileCode = '+1-876' WHERE name='Jamaica';

UPDATE Common.Countries SET MobileCode = '+251' WHERE name='Ethiopia';
UPDATE Common.Countries SET MobileCode = '+86' WHERE name='China';
UPDATE Common.Countries SET MobileCode = '+1-441' WHERE name='Bermuda';
UPDATE Common.Countries SET MobileCode = '+7' WHERE name='Kazakhstan';
UPDATE Common.Countries SET MobileCode = '+256' WHERE name='Uganda';
UPDATE Common.Countries SET MobileCode = '+1-264' WHERE name='Anguilla';
UPDATE Common.Countries SET MobileCode = '+218' WHERE name='Libya';
UPDATE Common.Countries SET MobileCode = '+257' WHERE name='Burundi';
UPDATE Common.Countries SET MobileCode = '+688' WHERE name='Tuvalu';
UPDATE Common.Countries SET MobileCode = '+374' WHERE name='Armenia';
UPDATE Common.Countries SET MobileCode = '+590' WHERE name='Saint Barthélemy';
UPDATE Common.Countries SET MobileCode = '+379' WHERE name='Vatican City';
UPDATE Common.Countries SET MobileCode = '+222' WHERE name='Mauritania';
UPDATE Common.Countries SET MobileCode = '+223' WHERE name='Mali';
UPDATE Common.Countries SET MobileCode = '+691' WHERE name='Micronesia (Federated States of)';
UPDATE Common.Countries SET MobileCode = '+998' WHERE name='Uzbekistan';
UPDATE Common.Countries SET MobileCode = '+61' WHERE name='Heard Island and McDonald Islands';
UPDATE Common.Countries SET MobileCode = '+508' WHERE name='Saint Pierre and Miquelon';
UPDATE Common.Countries SET MobileCode = '+224' WHERE name='Guinea';
UPDATE Common.Countries SET MobileCode = '+268' WHERE name='Eswatini';
UPDATE Common.Countries SET MobileCode = '+966' WHERE name='Saudi Arabia';
UPDATE Common.Countries SET MobileCode = '+594' WHERE name='French Guiana';
UPDATE Common.Countries SET MobileCode = '+1' WHERE name='United States';
UPDATE Common.Countries SET MobileCode = '+7' WHERE Nationality='Russian';
UPDATE Common.Countries SET MobileCode = '+500' WHERE Nationality='South Georgian';
UPDATE Common.Countries SET MobileCode = '+992' WHERE Nationality='Tajik';
UPDATE Common.Countries SET MobileCode = '+248' WHERE name='Seychelles';
UPDATE Common.Countries SET MobileCode = '+252' WHERE name='Somalia';
UPDATE Common.Countries SET MobileCode = '+599' WHERE name='Sint Eustatius';

UPDATE Common.Countries SET MobileCode = '+853' WHERE Nationality='Macaoan';
UPDATE Common.Countries SET MobileCode = '+239' WHERE Nationality='São Toméan';
UPDATE Common.Countries SET MobileCode = '+678' WHERE Nationality='Ni-Vanuatu';
UPDATE Common.Countries SET MobileCode = '+590' WHERE Nationality='Saint Martinois';
UPDATE Common.Countries SET MobileCode = '+423' WHERE Nationality='Liechtensteiner';
UPDATE Common.Countries SET MobileCode = '+220' WHERE Nationality='Gambian';
UPDATE Common.Countries SET MobileCode = '+234' WHERE Nationality='Nigerian';
UPDATE Common.Countries SET MobileCode = '+229' WHERE Nationality='Beninese';
UPDATE Common.Countries SET MobileCode = '+357' WHERE Nationality='Cypriot';
UPDATE Common.Countries SET MobileCode = '+255' WHERE Nationality='Tanzanian';
UPDATE Common.Countries SET MobileCode = '+1-284' WHERE Nationality='British Virgin Islander';
UPDATE Common.Countries SET MobileCode = '+595' WHERE Nationality='Paraguayan';
UPDATE Common.Countries SET MobileCode = '+354' WHERE Nationality='Icelander';
UPDATE Common.Countries SET MobileCode = '+225' WHERE Nationality='Ivorian';
UPDATE Common.Countries SET MobileCode = '+56' WHERE Nationality='Chilean';
UPDATE Common.Countries SET MobileCode = '+95' WHERE Nationality='Burmese';
UPDATE Common.Countries SET MobileCode = '+1-868' WHERE Nationality='Trinidadian';
UPDATE Common.Countries SET MobileCode = '+965' WHERE Nationality='Kuwaiti';
UPDATE Common.Countries SET MobileCode = '+262' WHERE Nationality='Réunionese';
UPDATE Common.Countries SET MobileCode = '+1-670' WHERE Nationality='Northern Mariana Islander';
UPDATE Common.Countries SET MobileCode = '+421' WHERE Nationality='Slovak';
UPDATE Common.Countries SET MobileCode = '+54' WHERE Nationality='Argentine';
UPDATE Common.Countries SET MobileCode = '+350' WHERE Nationality='Gibraltarian';
UPDATE Common.Countries SET MobileCode = '+975' WHERE Nationality='Bhutanese';
UPDATE Common.Countries SET MobileCode = '+61' WHERE Nationality='Christmas Islander';
UPDATE Common.Countries SET MobileCode = '+43' WHERE Nationality='Austrian';
UPDATE Common.Countries SET MobileCode = '+265' WHERE Nationality='Malawian';
UPDATE Common.Countries SET MobileCode = '+57' WHERE Nationality='Colombian';
UPDATE Common.Countries SET MobileCode = '+960' WHERE Nationality='Maldivian';
UPDATE Common.Countries SET MobileCode = '+238' WHERE Nationality='Cape Verdean';
UPDATE Common.Countries SET MobileCode = '+1-246' WHERE Nationality='Barbadian';
UPDATE Common.Countries SET MobileCode = '+227' WHERE Nationality='Nigerien';
UPDATE Common.Countries SET MobileCode = '+886' WHERE Nationality='Taiwanese';
UPDATE Common.Countries SET MobileCode = '+356' WHERE Nationality='Maltese';
UPDATE Common.Countries SET MobileCode = '+261' WHERE Nationality='Malagasy';
UPDATE Common.Countries SET MobileCode = '+976' WHERE Nationality='Mongolian';
UPDATE Common.Countries SET MobileCode = '+266' WHERE Nationality='Basotho';
UPDATE Common.Countries SET MobileCode = '+242' WHERE Nationality='Congolese';
UPDATE Common.Countries SET MobileCode = '+592' WHERE Nationality='Guyanese';
UPDATE Common.Countries SET MobileCode = '+61' WHERE Nationality='Cocos Islander';
UPDATE Common.Countries SET MobileCode = '+254' WHERE Nationality='Kenyan';
UPDATE Common.Countries SET MobileCode = '+682' WHERE Nationality='Cook Islander';
UPDATE Common.Countries SET MobileCode = '+675' WHERE Nationality='Papua New Guinean';
UPDATE Common.Countries SET MobileCode = '+93' WHERE Nationality='Afghan';
UPDATE Common.Countries SET MobileCode = '+968' WHERE Nationality='Omani';
UPDATE Common.Countries SET MobileCode = '+250' WHERE Nationality='Rwandan';

UPDATE Common.Countries SET MobileCode = '+1' WHERE name='United States Minor Outlying Islands';
UPDATE Common.Countries SET MobileCode = '+351' WHERE name='Portugal';
UPDATE Common.Countries SET MobileCode = '+599' WHERE name='Caribbean Netherlands';
UPDATE Common.Countries SET MobileCode = '+672' WHERE name='Norfolk Island';
UPDATE Common.Countries SET MobileCode = '+683' WHERE name='Niue';
UPDATE Common.Countries SET MobileCode = '+1-684' WHERE name='American Samoa';
UPDATE Common.Countries SET MobileCode = '+995' WHERE name='Georgia';
UPDATE Common.Countries SET MobileCode = '+1-809' WHERE name='Dominican Republic';
UPDATE Common.Countries SET MobileCode = '+31' WHERE name='Netherlands';
UPDATE Common.Countries SET MobileCode = '+672' WHERE name='Antarctica';
UPDATE Common.Countries SET MobileCode = '+1-721' WHERE name='Sint Maarten (Dutch part)';
UPDATE Common.Countries SET MobileCode = '+65' WHERE name='Singapore';
UPDATE Common.Countries SET MobileCode = '+352' WHERE name='Luxembourg';
UPDATE Common.Countries SET MobileCode = '+967' WHERE name='Yemen';
UPDATE Common.Countries SET MobileCode = '+355' WHERE name='Albania';
UPDATE Common.Countries SET MobileCode = '+993' WHERE name='Turkmenistan';
UPDATE Common.Countries SET MobileCode = '+32' WHERE name='Belgium';
UPDATE Common.Countries SET MobileCode = '+40' WHERE name='Romania';
UPDATE Common.Countries SET MobileCode = '+977' WHERE name='Nepal';
UPDATE Common.Countries SET MobileCode = '+389' WHERE name='North Macedonia';
UPDATE Common.Countries SET MobileCode = '+233' WHERE name='Ghana';
UPDATE Common.Countries SET MobileCode = '+290' WHERE name='Saint Helena, Ascension Island, Tristan da Cunha';
UPDATE Common.Countries SET MobileCode = '+692' WHERE name='Marshall Islands';
UPDATE Common.Countries SET MobileCode = '+64' WHERE name='New Zealand';
UPDATE Common.Countries SET MobileCode = '+39' WHERE name='Italy';
UPDATE Common.Countries SET MobileCode = '+63' WHERE name='Philippines';
UPDATE Common.Countries SET MobileCode = '+260' WHERE name='Zambia';
UPDATE Common.Countries SET MobileCode = '+52' WHERE name='Mexico';
UPDATE Common.Countries SET MobileCode = '+36' WHERE name='Hungary';
UPDATE Common.Countries SET MobileCode = '+243' WHERE name='Democratic Republic of the Congo';
UPDATE Common.Countries SET MobileCode = '+48' WHERE name='Poland';
UPDATE Common.Countries SET MobileCode = '+973' WHERE name='Bahrain';
UPDATE Common.Countries SET MobileCode = '+47' WHERE name='Norway';
UPDATE Common.Countries SET MobileCode = '+253' WHERE name='Djibouti';
UPDATE Common.Countries SET MobileCode = '+58' WHERE name='Venezuela';
UPDATE Common.Countries SET MobileCode = '+886' WHERE name='Taiwan (Province of China)';
UPDATE Common.Countries SET MobileCode = '+227' WHERE name='Niger';
UPDATE Common.Countries SET MobileCode = '+961' WHERE name='Lebanon';
UPDATE Common.Countries SET MobileCode = '+1-671' WHERE name='Guam';
UPDATE Common.Countries SET MobileCode = '+269' WHERE name='Comoros';
UPDATE Common.Countries SET MobileCode = '+44' WHERE name='United Kingdom';
UPDATE Common.Countries SET MobileCode = '+61' WHERE name='Australia';
UPDATE Common.Countries SET MobileCode = '+962' WHERE name='Jordan';
UPDATE Common.Countries SET MobileCode = '+599' WHERE name='Saba';
UPDATE Common.Countries SET MobileCode = '+232' WHERE name='Sierra Leone';
UPDATE Common.Countries SET MobileCode = '+82' WHERE name='Korea (the Republic of)';
UPDATE Common.Countries SET MobileCode = '+51' WHERE name='Peru';
UPDATE Common.Countries SET MobileCode = '+880' WHERE name='Bangladesh';
UPDATE Common.Countries SET MobileCode = '+597' WHERE name='Suriname';
UPDATE Common.Countries SET MobileCode = '+970' WHERE name='Palestine, State of';
UPDATE Common.Countries SET MobileCode = '+245' WHERE name='Guinea-Bissau';
UPDATE Common.Countries SET MobileCode = '+1-242' WHERE name='Bahamas';
UPDATE Common.Countries SET MobileCode = '+63' WHERE name='Philippines';
UPDATE Common.Countries SET MobileCode = '+61' WHERE name='Australia';
UPDATE Common.Countries SET MobileCode = '+596' WHERE name='Martinique';
UPDATE Common.Countries SET MobileCode = '+506' WHERE name='Costa Rica';
UPDATE Common.Countries SET MobileCode = '+94' WHERE name='Sri Lanka';
UPDATE Common.Countries SET MobileCode = '+376' WHERE name='Andorra';
UPDATE Common.Countries SET MobileCode = '+593' WHERE name='Ecuador';
UPDATE Common.Countries SET MobileCode = '+599' WHERE name='Curaçao';
UPDATE Common.Countries SET MobileCode = '+47' WHERE name='Svalbard, Jan Mayen';
UPDATE Common.Countries SET MobileCode = '+249' WHERE name='Sudan';
UPDATE Common.Countries SET MobileCode = '+690' WHERE name='Tokelau';
UPDATE Common.Countries SET MobileCode = '+41' WHERE name='Switzerland';
UPDATE Common.Countries SET MobileCode = '+386' WHERE name='Slovenia';
UPDATE Common.Countries SET MobileCode = '+216' WHERE name='Tunisia';
UPDATE Common.Countries SET MobileCode = '+34' WHERE name='Spain';
UPDATE Common.Countries SET MobileCode = '+90' WHERE name='Türkiye';
UPDATE Common.Countries SET MobileCode = '+61' WHERE name='Australia';
UPDATE Common.Countries SET MobileCode = '+20' WHERE name='Egypt';
UPDATE Common.Countries SET MobileCode = '+212' WHERE name='Morocco';
UPDATE Common.Countries SET MobileCode = '+262' WHERE name='Mayotte';
UPDATE Common.Countries SET MobileCode = '+359' WHERE name='Bulgaria';
UPDATE Common.Countries SET MobileCode = '+240' WHERE name='Equatorial Guinea';
UPDATE Common.Countries SET MobileCode = '+380' WHERE name='Ukraine';
UPDATE Common.Countries SET MobileCode = '+679' WHERE name='Fiji';
update Common.Countries set MobileCode = '+47' WHERE name='Bouvet Island'
update Common.Countries set MobileCode = '+49' WHERE name='Germany'
update Common.Countries set MobileCode = '+1' WHERE name='Canada'
update Common.Countries set MobileCode = '+692' WHERE name='Marshall Islands (the)'
update Common.Countries set MobileCode = '+372' WHERE name='Estonia'
update Common.Countries set MobileCode = '+692' WHERE name='Marshall Islands (the)'
update Common.Countries set MobileCode = '+1268' WHERE name='Antigua and Barbuda'
update Common.Countries set MobileCode = '+27' WHERE name='South Africa'
update Common.Countries set MobileCode = '+1' WHERE name='United States of America'
update Common.Countries set MobileCode = '+371' WHERE name='Latvia'
update Common.Countries set MobileCode = '+358' WHERE name='Finland'
update Common.Countries set MobileCode = '+212' WHERE name='Sahrawi Arab Democratic Republic'
update Common.Countries set MobileCode = '+236' WHERE name='Central African Republic'
update Common.Countries set MobileCode = '+7' WHERE name='Russian Federation (the)'
update Common.Countries set MobileCode = '+91' WHERE name='india'
update Common.Countries set MobileCode = '+389' WHERE name='Republic of Macedonia'
update Common.Countries set MobileCode = '+47' WHERE name='Jan Mayen'
update Common.Countries set MobileCode = '+505' WHERE name='Greenland'
update Common.Countries set MobileCode = '+220' WHERE name='The Gambia'
update Common.Countries set MobileCode = '+963' WHERE name='Syria'
update Common.Countries set MobileCode = '+502' WHERE name='Guatemala'
update Common.Countries set MobileCode = '+370' WHERE name='Lithuania'
update Common.Countries set MobileCode = '+82' WHERE name='Korea, South'
update Common.Countries set MobileCode = '+82' WHERE name='Korea, South'


UPDATE Common.Countries SET MobileCode = '+677' WHERE name='Solomon Islands';
UPDATE Common.Countries SET MobileCode = '+1784' WHERE name='Saint Vincent and the Grenadines';
UPDATE Common.Countries SET MobileCode = '+387' WHERE name='Bosnia and Herzegovina';
UPDATE Common.Countries SET MobileCode = '+298' WHERE name='Faroe Islands';
UPDATE Common.Countries SET MobileCode = '+63' WHERE name='Philippines (the)';
UPDATE Common.Countries SET MobileCode = '+507' WHERE name='Panama';
UPDATE Common.Countries SET MobileCode = '+1869' WHERE name='Saint Kitts and Nevis';
UPDATE Common.Countries SET MobileCode = '+1649' WHERE name='Turks and Caicos Islands (the)';
UPDATE Common.Countries SET MobileCode = '+35818' WHERE name='Åland Islands';
UPDATE Common.Countries SET MobileCode = '+58' WHERE name='Venezuela (Bolivarian Republic of)';
UPDATE Common.Countries SET MobileCode = '+92' WHERE name='Pakistan';
UPDATE Common.Countries SET MobileCode = '+33' WHERE name='France';
UPDATE Common.Countries SET MobileCode = '+378' WHERE name='San Marino';
UPDATE Common.Countries SET MobileCode = '+95' WHERE name='Myanmar';
UPDATE Common.Countries SET MobileCode = '+963' WHERE name='Syrian Arab Republic (the)';
UPDATE Common.Countries SET MobileCode = '+855' WHERE name='Cambodia';
UPDATE Common.Countries SET MobileCode = '+1473' WHERE name='Grenada';
UPDATE Common.Countries SET MobileCode = '+84' WHERE name='Vietnam';
UPDATE Common.Countries SET MobileCode = '+964' WHERE name='Iraq';
UPDATE Common.Countries SET MobileCode = '+674' WHERE name='Nauru';
UPDATE Common.Countries SET MobileCode = '+230' WHERE name='Mauritius';
UPDATE Common.Countries SET MobileCode = '+353' WHERE name='Ireland';
UPDATE Common.Countries SET MobileCode = '+82' WHERE name='South Korea';
UPDATE Common.Countries SET MobileCode = '+238' WHERE name='Cape Verde';
UPDATE Common.Countries SET MobileCode = '+377' WHERE name='Monaco';
UPDATE Common.Countries SET MobileCode = '+5997' WHERE name='Bonaire';
UPDATE Common.Countries SET MobileCode = '+258' WHERE name='Mozambique';
UPDATE Common.Countries SET MobileCode = '+213' WHERE name='Algeria';
UPDATE Common.Countries SET MobileCode = '+246' WHERE name='British Indian Ocean Territory (the)';
UPDATE Common.Countries SET MobileCode = '+503' WHERE name='El Salvador';
UPDATE Common.Countries SET MobileCode = '+420' WHERE name='Czech Republic';
UPDATE Common.Countries SET MobileCode = '+590' WHERE name='Guadeloupe';
UPDATE Common.Countries SET MobileCode = '+82' WHERE name='South Korea';
UPDATE Common.Countries SET MobileCode = '+504' WHERE name='Honduras';
UPDATE Common.Countries SET MobileCode = '+44' WHERE name='United Kingdom of Great Britain and Northern Ireland';
UPDATE Common.Countries SET MobileCode = '+46' WHERE name='Sweden';
UPDATE Common.Countries SET MobileCode = '+45' WHERE name='Denmark';
UPDATE Common.Countries SET MobileCode = '+1784' WHERE name='Saint Vincent and the Grenadines';
UPDATE Common.Countries SET MobileCode = '+385' WHERE name='Croatia';
UPDATE Common.Countries SET MobileCode = '+598' WHERE name='Uruguay';
UPDATE Common.Countries SET MobileCode = '+684' WHERE name='Samoa';
UPDATE Common.Countries SET MobileCode = '+237' WHERE name='Cameroon';
UPDATE Common.Countries SET MobileCode = '+972' WHERE name='Israel';
UPDATE Common.Countries SET MobileCode = '+500' WHERE name='Falkland Islands';
UPDATE Common.Countries SET MobileCode = '+264' WHERE name='Namibia';
UPDATE Common.Countries SET MobileCode = '+1242' WHERE name='The Bahamas';
UPDATE Common.Countries SET MobileCode = '+1345' WHERE name='Cayman Islands';
UPDATE Common.Countries SET MobileCode = '+1345' WHERE name='Cayman Islands';
UPDATE Common.Countries SET MobileCode = '+670' WHERE name='Timor-Leste';
UPDATE Common.Countries SET MobileCode = '+1-787' WHERE name='Puerto Rico';
UPDATE Common.Countries SET MobileCode = '+211' WHERE name='South Sudan';
UPDATE Common.Countries SET MobileCode = '+1-664' WHERE name='Montserrat';
UPDATE Common.Countries SET MobileCode = '+850' WHERE name='North Korea';
UPDATE Common.Countries SET MobileCode = '+850' WHERE name='Korea, North';
UPDATE Common.Countries SET MobileCode = '+850' WHERE name='Korea (the Democratic People''s Republic of)';
UPDATE Common.Countries SET MobileCode = '+852' WHERE name='Hong Kong';
UPDATE Common.Countries SET MobileCode = '+90' WHERE name='Turkey';
UPDATE Common.Countries SET MobileCode = '+297' WHERE name='Aruba';
UPDATE Common.Countries SET MobileCode = '+44' WHERE name='Guernsey';
UPDATE Common.Countries SET MobileCode = '+505' WHERE name='Nicaragua';
UPDATE Common.Countries SET MobileCode = '+505' WHERE name='Nicaragua';
UPDATE Common.Countries SET MobileCode = '+44' WHERE name='Jersey';











