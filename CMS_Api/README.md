php 8.3
laravlel 11.0
mysql 8.5
================
# WIP
- https://docs.google.com/document/d/1VSGHN5E8v3VOxydbpfkXkXOI5dkSr_RiZJf09yfh4Xs/edit?usp=sharing
# API Spec
- https://docs.google.com/document/d/1evHxDXD2kglL9h5kkM0eZGvaUxSknvmRQg3JuYe24YE/edit?tab=t.0#heading=h.1o4e25u1oh7u
# Database Design
- https://docs.google.com/spreadsheets/d/1IoI6ffzxKeG8LtV4JD-msJtnJuWYiKLni7Uhh67QrI8/edit?usp=sharing
# CMS Backend API Documentation

## Overview

This document provides frontend developers with API integration guidelines for the CMS Backend System.

The backend exposes RESTful APIs for:

* Authentication
* Users & Roles
* Menus & Pages
* Posts & Comments
* Documents
* Banners
* Categories
* Departments
* Branches
* Inquiry Management

---

# Base URL

```bash
{{based_url}}/api
```

Example:

```bash
https://example.com/api
```

---

# Authentication

The API uses Bearer Token Authentication.

## Login

### Endpoint

```http
POST /login
```

### Request Body

```json
{
  "email": "user@gmail.com",
  "password": "111111",
  "is_remember_me": true,
  "signin_attempts": 1
}
```

### Success Response

```json
{
  "token": "your_access_token"
}
```

---

# Authorization Header

For protected APIs:

```http
Authorization: Bearer {token}
```

---

# Common Query Parameters

| Parameter | Description                         |
| --------- | ----------------------------------- |
| lng       | Language support (`en`, `my`, `ch`) |

Example:

```http
GET /menu?lng=en
```

---

# API Modules

---

# Department APIs

## Get Departments

```http
GET /department
```

### With Language

```http
GET /department?lng=my
```

---

## Create Department

```http
POST /department
```

### Body

```json
{
  "name_en": "Banking",
  "name_my": "ဘဏ်ခင်း",
  "code": "BK-001",
  "extension_phone": "0977132456",
  "email": "banking@gmail.com"
}
```

---

## Update Department

```http
PUT /department/{id}
```

---

## Delete Department

```http
DELETE /department/{id}
```

---

# Banner APIs

## Get Banners

```http
GET /banner
```

---

## Get Banners by Page

```http
GET /banner/page/{page_id}?lng=en
```

---

## Create Banner

```http
POST /banner
```

### Content Type

```http
multipart/form-data
```

### Fields

| Field             | Type            |
| ----------------- | --------------- |
| title_en          | string          |
| title_my          | string          |
| title_ch          | string          |
| image_desktop_url | file            |
| image_mobile_url  | file            |
| page_id           | number          |
| sort_order        | number          |
| content_en        | string          |
| content_my        | string          |
| content_ch        | string          |
| status            | draft/published |

---

# Branch APIs

## Get Branches

```http
GET /branch
```

---

## Create Branch

```http
POST /branch
```

### Body

```json
{
  "department_id": 1,
  "type": "branch",
  "name_en": "Main Branch",
  "name_my": "ရုံးချုပ်",
  "address_en": "Yangon",
  "city_id": 1,
  "township_id": 1,
  "region_state_id": 1,
  "distinct_id": 1,
  "phone_numbers": "+959123456789",
  "latitude": 16.8409,
  "longitude": 96.1735,
  "status": "published"
}
```

---

# Category APIs

## Get Categories

```http
GET /category
```

---

## Parent Child Categories

```http
GET /category/parent_child
```

---

## Create Category

```http
POST /category
```

### Body

```json
{
  "parent_id": 1,
  "name_en": "Deposit",
  "name_my": "ဒီပိုးစစ်",
  "slug": "deposit",
  "sort_order": 1
}
```

---

# Menu APIs

## Get Menus

```http
GET /menu
```

---

## Parent Child Menus

```http
GET /menu/parent_child
```

---

## Create Menu

```http
POST /menu
```

### Body

```json
{
  "name_en": "Deposit",
  "name_my": "အပ်ငွေ",
  "name_ch": "存款",
  "slug": "deposit_menu",
  "menu_route": "/deposit",
  "icon_class_name": "fa-solid fa-piggy-bank",
  "status": "published"
}
```

---

# Menu Item APIs

## Get Menu Items

```http
GET /menu-item
```

---

## Create Menu Item

```http
POST /menu-item
```

### Body

```json
{
  "menu_id": 5,
  "title_en": "Deposit Accounts",
  "title_my": "အပ်ငွေ အကောင့်များ",
  "title_ch": "存款账户",
  "route_url": "/deposit/accounts",
  "sort_order": 2
}
```

---

# Page APIs

## Get Pages

```http
GET /page
```

---

## Get Page by Menu Item

```http
GET /page/menu_item_id/{id}?lng=en
```

---

## Create Page

```http
POST /page
```

### Body

```json
{
  "menu_id": 1,
  "menu_item_id": 2,
  "title_en": "Current Deposit",
  "slug": "current-deposit",
  "content_en": "<h1>Current Deposit</h1>",
  "route_url": "https://example.com/current-deposit",
  "status": "published"
}
```

---

# Document APIs

## Get Documents

```http
GET /document
```

---

## Create Document

```http
POST /document
```

### Content Type

```http
multipart/form-data
```

### Fields

| Field         | Type            |
| ------------- | --------------- |
| department_id | number          |
| category_id   | number          |
| title_en      | string          |
| title_my      | string          |
| file_path     | file            |
| posted_year   | number          |
| status        | draft/published |

---

# Post APIs

## Get Posts

```http
GET /post
```

---

## Create Post

```http
POST /post
```

### Content Type

```http
multipart/form-data
```

### Fields

| Field          | Type            |
| -------------- | --------------- |
| author_id      | number          |
| category_id    | number          |
| department_id  | number          |
| title_en       | string          |
| slug           | string          |
| content_en     | string          |
| status         | draft/published |
| is_public      | boolean         |
| featured_image | file            |

---

# Comment APIs

## Get Comments

```http
GET /comment
```

---

## Create Comment

```http
POST /comment
```

### Body

```json
{
  "post_id": 1,
  "guest_name": "Aye",
  "guest_email": "aye@gmail.com",
  "content": "I interested it",
  "status": "pending"
}
```

---

# User APIs

## Get Users

```http
GET /user
```

---

## Create User

```http
POST /user
```

### Body

```json
{
  "name": "Eh Eh",
  "department_id": 1,
  "email": "eheh@gmail.com",
  "password": "111111"
}
```

---

## User Profile

```http
GET /profile
```

---

# Role APIs

## Get Roles

```http
GET /role
```

---

## Create Role

```http
POST /role
```

### Body

```json
{
  "name": "Head Office"
}
```

---

# Permission APIs

## Get Permissions

```http
GET /permission
```

---

## Create Permission

```http
POST /permission
```

### Body

```json
{
  "name": "Delete Posts",
  "slug": "delete_posts"
}
```

---

# User Role APIs

## Assign Role to User

```http
POST /user-role
```

### Body

```json
{
  "user_id": 2,
  "role_id": 1,
  "assigned_by": 1
}
```

---

# Permission Role APIs

## Assign Permission to Role

```http
POST /permission-role
```

### Body

```json
{
  "permission_id": 2,
  "role_id": 2
}
```

---

# Inquiry APIs

## Get Inquiries

```http
GET /inquiry
```

---

## Create Inquiry

```http
POST /inquiry
```

### Body

```json
{
  "contact_name": "Something",
  "contact_email": "ss@gmail.com",
  "phone": "09986062685",
  "subject": "Test",
  "message": "Something was wrong",
  "department_id": 1,
  "status": "new"
}
```

---

# Tag APIs

## Search Tags

```http
GET /tag/search?q=deposit
```

---

# Status Values

Common statuses used across APIs:

| Status      |
| ----------- |
| draft       |
| published   |
| pending     |
| spam        |
| new         |
| in_progress |

---

# End of Documentation

# ENV  File Update
```
SIGNIN_ATTEMPT_COUNT=5
MAX_FILE_SIZE=5
BRANCH_MODULE_TYPE="[\"branch\", \"atm\", \"head_office\"]"
JOBCAREER_MODULE_POSITION="[\"HR Manager\", \"Accountance\", \"Infra Manager\"]"
COMMENT_MODULE_STATUS="[\"commented\", \"approved\", \"spam\", \"removed\"]"
POST_MODULE_STATUS="[\"draft\", \"published\", \"archived\"]"
INQUIRE_MODULE_STATUS="[\"new\", \"in_progress\", \"resolved\", \"spam\"]"
JOBCAREER_MODULE_STATUS="[\"open\", \"new\", \"announcement\", \"closed\"]"
JOBAPPLICANT_MODULE_STATUS="[\"received\", \"review-progress\", \"interview\", \"negotiation-failed\",\"offered\"]"
MENU_MODULE_STATUS="[\"draft\", \"published\"]"
MENUITEM_MODULE_STATUS="[\"draft\", \"published\"]"
BRANCH_MODULE_STATUS="[\"draft\", \"published\"]"
PAGE_MODULE_STATUS="[\"draft\", \"published\"]"
DOCUMENT_MODULE_STATUS="[\"draft\", \"published\"]"
BANNER_MODULE_STATUS="[\"draft\", \"published\"]"
FORMFIELD_MODULE_FIELDTYPE="[\"text\", \"number\", \"email\", \"tel\", \"password\", \"textarea\", \"date\", \"datetime\", \"time\", \"select\", \"radio\", \"checkbox\", \"checkbox_group\", \"file\", \"image\", \"range\", \"hidden\", \"heading\", \"paragraph\"]"
FORMSUBMISSIONS_STATUS="[\"pending\", \"under_review\", \"requires_more_info\", \"approved\", \"rejected\", \"cancelled\"]"
```
