---
title: EventManager, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null v1.0
language_tabs:
  - shell: Shell
  - http: HTTP
  - javascript: JavaScript
  - ruby: Ruby
  - python: Python
  - php: PHP
  - java: Java
  - go: Go
toc_footers: []
includes: []
search: true
highlight_theme: darkula
headingLevel: 2

---

<!-- Generator: Widdershins v4.0.1 -->

<h1 id="eventmanager-version-1-0-0-0-culture-neutral-publickeytoken-null">EventManager, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null v1.0</h1>

> Scroll down for code samples, example requests and responses. Select a language for code samples from the tabs above or the mobile navigation menu.

<h1 id="eventmanager-version-1-0-0-0-culture-neutral-publickeytoken-null-events">Events</h1>

## get__api_Events_{id}

> Code samples

```shell
# You can also use wget
curl -X GET /api/Events/{id} \
  -H 'Accept: text/plain'

```

```http
GET /api/Events/{id} HTTP/1.1

Accept: text/plain

```

```javascript

const headers = {
  'Accept':'text/plain'
};

fetch('/api/Events/{id}',
{
  method: 'GET',

  headers: headers
})
.then(function(res) {
    return res.json();
}).then(function(body) {
    console.log(body);
});

```

```ruby
require 'rest-client'
require 'json'

headers = {
  'Accept' => 'text/plain'
}

result = RestClient.get '/api/Events/{id}',
  params: {
  }, headers: headers

p JSON.parse(result)

```

```python
import requests
headers = {
  'Accept': 'text/plain'
}

r = requests.get('/api/Events/{id}', headers = headers)

print(r.json())

```

```php
<?php

require 'vendor/autoload.php';

$headers = array(
    'Accept' => 'text/plain',
);

$client = new \GuzzleHttp\Client();

// Define array of request body.
$request_body = array();

try {
    $response = $client->request('GET','/api/Events/{id}', array(
        'headers' => $headers,
        'json' => $request_body,
       )
    );
    print_r($response->getBody()->getContents());
 }
 catch (\GuzzleHttp\Exception\BadResponseException $e) {
    // handle exception or api errors.
    print_r($e->getMessage());
 }

 // ...

```

```java
URL obj = new URL("/api/Events/{id}");
HttpURLConnection con = (HttpURLConnection) obj.openConnection();
con.setRequestMethod("GET");
int responseCode = con.getResponseCode();
BufferedReader in = new BufferedReader(
    new InputStreamReader(con.getInputStream()));
String inputLine;
StringBuffer response = new StringBuffer();
while ((inputLine = in.readLine()) != null) {
    response.append(inputLine);
}
in.close();
System.out.println(response.toString());

```

```go
package main

import (
       "bytes"
       "net/http"
)

func main() {

    headers := map[string][]string{
        "Accept": []string{"text/plain"},
    }

    data := bytes.NewBuffer([]byte{jsonReq})
    req, err := http.NewRequest("GET", "/api/Events/{id}", data)
    req.Header = headers

    client := &http.Client{}
    resp, err := client.Do(req)
    // ...
}

```

`GET /api/Events/{id}`

*Метод возвращает информацию о событии по его id*

<h3 id="get__api_events_{id}-parameters">Parameters</h3>

|Name|In|Type|Required|Description|
|---|---|---|---|---|
|id|path|integer(int32)|true|Параметр id, для получения информации о связанном событии|

> Example responses

> 200 Response

```
{"data":{"id":0,"title":"string","description":"string","startAt":"2019-08-24T14:15:22Z","endAt":"2019-08-24T14:15:22Z"}}
```

```json
{
  "data": {
    "id": 0,
    "title": "string",
    "description": "string",
    "startAt": "2019-08-24T14:15:22Z",
    "endAt": "2019-08-24T14:15:22Z"
  }
}
```

<h3 id="get__api_events_{id}-responses">Responses</h3>

|Status|Meaning|Description|Schema|
|---|---|---|---|
|200|[OK](https://tools.ietf.org/html/rfc7231#section-6.3.1)|Возвращается JSON-структура `ApiResult<EventResponseDto>` с информацией о событии
            и HTTP статус-кодом `200 Ok` в случае успеха|[EventResponseDtoApiResult](#schemaeventresponsedtoapiresult)|
|404|[Not Found](https://tools.ietf.org/html/rfc7231#section-6.5.4)|Возвращается JSON-структура `ProblemDetails` с описанием возникшей при получении события проблемы
            и HTTP статус-кодом `404 NotFound` в случае не удачи|[ProblemDetails](#schemaproblemdetails)|

<aside class="success">
This operation does not require authentication
</aside>

## put__api_Events_{id}

> Code samples

```shell
# You can also use wget
curl -X PUT /api/Events/{id} \
  -H 'Content-Type: application/json' \
  -H 'Accept: text/plain'

```

```http
PUT /api/Events/{id} HTTP/1.1

Content-Type: application/json
Accept: text/plain

```

```javascript
const inputBody = '{
  "title": "string",
  "description": "string",
  "startAt": "2019-08-24T14:15:22Z",
  "endAt": "2019-08-24T14:15:22Z"
}';
const headers = {
  'Content-Type':'application/json',
  'Accept':'text/plain'
};

fetch('/api/Events/{id}',
{
  method: 'PUT',
  body: inputBody,
  headers: headers
})
.then(function(res) {
    return res.json();
}).then(function(body) {
    console.log(body);
});

```

```ruby
require 'rest-client'
require 'json'

headers = {
  'Content-Type' => 'application/json',
  'Accept' => 'text/plain'
}

result = RestClient.put '/api/Events/{id}',
  params: {
  }, headers: headers

p JSON.parse(result)

```

```python
import requests
headers = {
  'Content-Type': 'application/json',
  'Accept': 'text/plain'
}

r = requests.put('/api/Events/{id}', headers = headers)

print(r.json())

```

```php
<?php

require 'vendor/autoload.php';

$headers = array(
    'Content-Type' => 'application/json',
    'Accept' => 'text/plain',
);

$client = new \GuzzleHttp\Client();

// Define array of request body.
$request_body = array();

try {
    $response = $client->request('PUT','/api/Events/{id}', array(
        'headers' => $headers,
        'json' => $request_body,
       )
    );
    print_r($response->getBody()->getContents());
 }
 catch (\GuzzleHttp\Exception\BadResponseException $e) {
    // handle exception or api errors.
    print_r($e->getMessage());
 }

 // ...

```

```java
URL obj = new URL("/api/Events/{id}");
HttpURLConnection con = (HttpURLConnection) obj.openConnection();
con.setRequestMethod("PUT");
int responseCode = con.getResponseCode();
BufferedReader in = new BufferedReader(
    new InputStreamReader(con.getInputStream()));
String inputLine;
StringBuffer response = new StringBuffer();
while ((inputLine = in.readLine()) != null) {
    response.append(inputLine);
}
in.close();
System.out.println(response.toString());

```

```go
package main

import (
       "bytes"
       "net/http"
)

func main() {

    headers := map[string][]string{
        "Content-Type": []string{"application/json"},
        "Accept": []string{"text/plain"},
    }

    data := bytes.NewBuffer([]byte{jsonReq})
    req, err := http.NewRequest("PUT", "/api/Events/{id}", data)
    req.Header = headers

    client := &http.Client{}
    resp, err := client.Do(req)
    // ...
}

```

`PUT /api/Events/{id}`

*Метод обновляет сущевствующее событие*

> Body parameter

```json
{
  "title": "string",
  "description": "string",
  "startAt": "2019-08-24T14:15:22Z",
  "endAt": "2019-08-24T14:15:22Z"
}
```

<h3 id="put__api_events_{id}-parameters">Parameters</h3>

|Name|In|Type|Required|Description|
|---|---|---|---|---|
|id|path|integer(int32)|true|Параметр id, указывает на обновляемое событие|
|body|body|[EventRequestDto](#schemaeventrequestdto)|false|Набор данных необходимых для обновления сущевствующего события|

> Example responses

> 200 Response

```
{"data":{"id":0,"title":"string","description":"string","startAt":"2019-08-24T14:15:22Z","endAt":"2019-08-24T14:15:22Z"}}
```

```json
{
  "data": {
    "id": 0,
    "title": "string",
    "description": "string",
    "startAt": "2019-08-24T14:15:22Z",
    "endAt": "2019-08-24T14:15:22Z"
  }
}
```

<h3 id="put__api_events_{id}-responses">Responses</h3>

|Status|Meaning|Description|Schema|
|---|---|---|---|
|200|[OK](https://tools.ietf.org/html/rfc7231#section-6.3.1)|Возвращается JSON-структура `ApiResult<EventResponseDto>` с обновленным событием
            и HTTP статус-кодом `200 Ok` в случае успеха|[EventResponseDtoApiResult](#schemaeventresponsedtoapiresult)|
|404|[Not Found](https://tools.ietf.org/html/rfc7231#section-6.5.4)|Возвращается JSON-структура `ProblemDetails` с описанием возникшей при обновлении проблемы
            и HTTP статус-кодом `404 NotFound` в случае не удачи|[ProblemDetails](#schemaproblemdetails)|

<aside class="success">
This operation does not require authentication
</aside>

## delete__api_Events_{id}

> Code samples

```shell
# You can also use wget
curl -X DELETE /api/Events/{id} \
  -H 'Accept: text/plain'

```

```http
DELETE /api/Events/{id} HTTP/1.1

Accept: text/plain

```

```javascript

const headers = {
  'Accept':'text/plain'
};

fetch('/api/Events/{id}',
{
  method: 'DELETE',

  headers: headers
})
.then(function(res) {
    return res.json();
}).then(function(body) {
    console.log(body);
});

```

```ruby
require 'rest-client'
require 'json'

headers = {
  'Accept' => 'text/plain'
}

result = RestClient.delete '/api/Events/{id}',
  params: {
  }, headers: headers

p JSON.parse(result)

```

```python
import requests
headers = {
  'Accept': 'text/plain'
}

r = requests.delete('/api/Events/{id}', headers = headers)

print(r.json())

```

```php
<?php

require 'vendor/autoload.php';

$headers = array(
    'Accept' => 'text/plain',
);

$client = new \GuzzleHttp\Client();

// Define array of request body.
$request_body = array();

try {
    $response = $client->request('DELETE','/api/Events/{id}', array(
        'headers' => $headers,
        'json' => $request_body,
       )
    );
    print_r($response->getBody()->getContents());
 }
 catch (\GuzzleHttp\Exception\BadResponseException $e) {
    // handle exception or api errors.
    print_r($e->getMessage());
 }

 // ...

```

```java
URL obj = new URL("/api/Events/{id}");
HttpURLConnection con = (HttpURLConnection) obj.openConnection();
con.setRequestMethod("DELETE");
int responseCode = con.getResponseCode();
BufferedReader in = new BufferedReader(
    new InputStreamReader(con.getInputStream()));
String inputLine;
StringBuffer response = new StringBuffer();
while ((inputLine = in.readLine()) != null) {
    response.append(inputLine);
}
in.close();
System.out.println(response.toString());

```

```go
package main

import (
       "bytes"
       "net/http"
)

func main() {

    headers := map[string][]string{
        "Accept": []string{"text/plain"},
    }

    data := bytes.NewBuffer([]byte{jsonReq})
    req, err := http.NewRequest("DELETE", "/api/Events/{id}", data)
    req.Header = headers

    client := &http.Client{}
    resp, err := client.Do(req)
    // ...
}

```

`DELETE /api/Events/{id}`

*Метод удаляет сущевствующее событие*

<h3 id="delete__api_events_{id}-parameters">Parameters</h3>

|Name|In|Type|Required|Description|
|---|---|---|---|---|
|id|path|integer(int32)|true|Индекс удаляемого события|

> Example responses

> 200 Response

```
{"data":true}
```

```json
{
  "data": true
}
```

<h3 id="delete__api_events_{id}-responses">Responses</h3>

|Status|Meaning|Description|Schema|
|---|---|---|---|
|200|[OK](https://tools.ietf.org/html/rfc7231#section-6.3.1)|Возвращается JSON-структура `ApiResult<bool>` с флагом обновлено событие или нет
            и HTTP статус-кодом `200 Ok` в случае успеха|[BooleanApiResult](#schemabooleanapiresult)|
|404|[Not Found](https://tools.ietf.org/html/rfc7231#section-6.5.4)|Возвращается JSON-структура `ProblemDetails` с описанием возникшей при удалении проблемы
            и HTTP статус-кодом `404 NotFound` в случае не удачи|[ProblemDetails](#schemaproblemdetails)|

<aside class="success">
This operation does not require authentication
</aside>

## get__api_Events

> Code samples

```shell
# You can also use wget
curl -X GET /api/Events \
  -H 'Accept: text/plain'

```

```http
GET /api/Events HTTP/1.1

Accept: text/plain

```

```javascript

const headers = {
  'Accept':'text/plain'
};

fetch('/api/Events',
{
  method: 'GET',

  headers: headers
})
.then(function(res) {
    return res.json();
}).then(function(body) {
    console.log(body);
});

```

```ruby
require 'rest-client'
require 'json'

headers = {
  'Accept' => 'text/plain'
}

result = RestClient.get '/api/Events',
  params: {
  }, headers: headers

p JSON.parse(result)

```

```python
import requests
headers = {
  'Accept': 'text/plain'
}

r = requests.get('/api/Events', headers = headers)

print(r.json())

```

```php
<?php

require 'vendor/autoload.php';

$headers = array(
    'Accept' => 'text/plain',
);

$client = new \GuzzleHttp\Client();

// Define array of request body.
$request_body = array();

try {
    $response = $client->request('GET','/api/Events', array(
        'headers' => $headers,
        'json' => $request_body,
       )
    );
    print_r($response->getBody()->getContents());
 }
 catch (\GuzzleHttp\Exception\BadResponseException $e) {
    // handle exception or api errors.
    print_r($e->getMessage());
 }

 // ...

```

```java
URL obj = new URL("/api/Events");
HttpURLConnection con = (HttpURLConnection) obj.openConnection();
con.setRequestMethod("GET");
int responseCode = con.getResponseCode();
BufferedReader in = new BufferedReader(
    new InputStreamReader(con.getInputStream()));
String inputLine;
StringBuffer response = new StringBuffer();
while ((inputLine = in.readLine()) != null) {
    response.append(inputLine);
}
in.close();
System.out.println(response.toString());

```

```go
package main

import (
       "bytes"
       "net/http"
)

func main() {

    headers := map[string][]string{
        "Accept": []string{"text/plain"},
    }

    data := bytes.NewBuffer([]byte{jsonReq})
    req, err := http.NewRequest("GET", "/api/Events", data)
    req.Header = headers

    client := &http.Client{}
    resp, err := client.Do(req)
    // ...
}

```

`GET /api/Events`

*Метод возвращает информацию о событии по его id*

<h3 id="get__api_events-parameters">Parameters</h3>

|Name|In|Type|Required|Description|
|---|---|---|---|---|
|title|query|string|false|Параметр title, для получения всех событий поля title которых содержит строку указанную в параметре.|
|fromDate|query|string(date-time)|false|Параметр fromDate, для получения всех событий начавшихся с даты fromDate и позже.|
|toDate|query|string(date-time)|false|Параметр toDate, для получения всех событий начавшихся до даты fromDate и позже.|
|page|query|integer(int32)|false|Параметр page, номер страници (по умолчанию 1).|
|pageSize|query|integer(int32)|false|Параметр pageSize, колличество событий на страницу (по умолчанию 10).|

> Example responses

> 200 Response

```
{"data":[{"id":0,"title":"string","description":"string","startAt":"2019-08-24T14:15:22Z","endAt":"2019-08-24T14:15:22Z"}]}
```

```json
{
  "data": [
    {
      "id": 0,
      "title": "string",
      "description": "string",
      "startAt": "2019-08-24T14:15:22Z",
      "endAt": "2019-08-24T14:15:22Z"
    }
  ]
}
```

<h3 id="get__api_events-responses">Responses</h3>

|Status|Meaning|Description|Schema|
|---|---|---|---|
|200|[OK](https://tools.ietf.org/html/rfc7231#section-6.3.1)|Возвращается JSON-структура `ApiResult<EventResponseDto>` с информацией о событии
            и HTTP статус-кодом `200 Ok` в случае успеха|[EventResponseDtoListApiResult](#schemaeventresponsedtolistapiresult)|
|404|[Not Found](https://tools.ietf.org/html/rfc7231#section-6.5.4)|Возвращается JSON-структура `ProblemDetails` с описанием возникшей при получении события проблемы
            и HTTP статус-кодом `404 NotFound` в случае не удачи|[ProblemDetails](#schemaproblemdetails)|

<aside class="success">
This operation does not require authentication
</aside>

## post__api_Events

> Code samples

```shell
# You can also use wget
curl -X POST /api/Events \
  -H 'Content-Type: application/json' \
  -H 'Accept: text/plain'

```

```http
POST /api/Events HTTP/1.1

Content-Type: application/json
Accept: text/plain

```

```javascript
const inputBody = '{
  "title": "string",
  "description": "string",
  "startAt": "2019-08-24T14:15:22Z",
  "endAt": "2019-08-24T14:15:22Z"
}';
const headers = {
  'Content-Type':'application/json',
  'Accept':'text/plain'
};

fetch('/api/Events',
{
  method: 'POST',
  body: inputBody,
  headers: headers
})
.then(function(res) {
    return res.json();
}).then(function(body) {
    console.log(body);
});

```

```ruby
require 'rest-client'
require 'json'

headers = {
  'Content-Type' => 'application/json',
  'Accept' => 'text/plain'
}

result = RestClient.post '/api/Events',
  params: {
  }, headers: headers

p JSON.parse(result)

```

```python
import requests
headers = {
  'Content-Type': 'application/json',
  'Accept': 'text/plain'
}

r = requests.post('/api/Events', headers = headers)

print(r.json())

```

```php
<?php

require 'vendor/autoload.php';

$headers = array(
    'Content-Type' => 'application/json',
    'Accept' => 'text/plain',
);

$client = new \GuzzleHttp\Client();

// Define array of request body.
$request_body = array();

try {
    $response = $client->request('POST','/api/Events', array(
        'headers' => $headers,
        'json' => $request_body,
       )
    );
    print_r($response->getBody()->getContents());
 }
 catch (\GuzzleHttp\Exception\BadResponseException $e) {
    // handle exception or api errors.
    print_r($e->getMessage());
 }

 // ...

```

```java
URL obj = new URL("/api/Events");
HttpURLConnection con = (HttpURLConnection) obj.openConnection();
con.setRequestMethod("POST");
int responseCode = con.getResponseCode();
BufferedReader in = new BufferedReader(
    new InputStreamReader(con.getInputStream()));
String inputLine;
StringBuffer response = new StringBuffer();
while ((inputLine = in.readLine()) != null) {
    response.append(inputLine);
}
in.close();
System.out.println(response.toString());

```

```go
package main

import (
       "bytes"
       "net/http"
)

func main() {

    headers := map[string][]string{
        "Content-Type": []string{"application/json"},
        "Accept": []string{"text/plain"},
    }

    data := bytes.NewBuffer([]byte{jsonReq})
    req, err := http.NewRequest("POST", "/api/Events", data)
    req.Header = headers

    client := &http.Client{}
    resp, err := client.Do(req)
    // ...
}

```

`POST /api/Events`

*Метод создает новое событие*

> Body parameter

```json
{
  "title": "string",
  "description": "string",
  "startAt": "2019-08-24T14:15:22Z",
  "endAt": "2019-08-24T14:15:22Z"
}
```

<h3 id="post__api_events-parameters">Parameters</h3>

|Name|In|Type|Required|Description|
|---|---|---|---|---|
|body|body|[EventRequestDto](#schemaeventrequestdto)|false|Набор данных необходимых для создания нового события|

> Example responses

> 201 Response

```
{"data":{"id":0,"title":"string","description":"string","startAt":"2019-08-24T14:15:22Z","endAt":"2019-08-24T14:15:22Z"}}
```

```json
{
  "data": {
    "id": 0,
    "title": "string",
    "description": "string",
    "startAt": "2019-08-24T14:15:22Z",
    "endAt": "2019-08-24T14:15:22Z"
  }
}
```

<h3 id="post__api_events-responses">Responses</h3>

|Status|Meaning|Description|Schema|
|---|---|---|---|
|201|[Created](https://tools.ietf.org/html/rfc7231#section-6.3.2)|Возвращается JSON-структура `ApiResult<EventResponseDto>` с созданым событием
            и HTTP статус-кодом `201 Created` в случае успеха|[EventResponseDtoApiResult](#schemaeventresponsedtoapiresult)|
|400|[Bad Request](https://tools.ietf.org/html/rfc7231#section-6.5.1)|Возвращается JSON-структура `ProblemDetails` с описанием проблемы
            и HTTP статус-кодом `409 Conflict` в случае не удачи|None|
|409|[Conflict](https://tools.ietf.org/html/rfc7231#section-6.5.8)|Conflict|[ProblemDetails](#schemaproblemdetails)|

<aside class="success">
This operation does not require authentication
</aside>

# Schemas

<h2 id="tocS_BooleanApiResult">BooleanApiResult</h2>
<!-- backwards compatibility -->
<a id="schemabooleanapiresult"></a>
<a id="schema_BooleanApiResult"></a>
<a id="tocSbooleanapiresult"></a>
<a id="tocsbooleanapiresult"></a>

```json
{
  "data": true
}

```

Класс результата с данными полученными в результате выполнения запроса

### Properties

|Name|Type|Required|Restrictions|Description|
|---|---|---|---|---|
|data|boolean|true|none|Результат работы запроса|

<h2 id="tocS_EventRequestDto">EventRequestDto</h2>
<!-- backwards compatibility -->
<a id="schemaeventrequestdto"></a>
<a id="schema_EventRequestDto"></a>
<a id="tocSeventrequestdto"></a>
<a id="tocseventrequestdto"></a>

```json
{
  "title": "string",
  "description": "string",
  "startAt": "2019-08-24T14:15:22Z",
  "endAt": "2019-08-24T14:15:22Z"
}

```

DTO входной модели события

### Properties

|Name|Type|Required|Restrictions|Description|
|---|---|---|---|---|
|title|string|true|none|Название события|
|description|string¦null|false|none|Описание события|
|startAt|string(date-time)¦null|false|none|Начало события|
|endAt|string(date-time)¦null|false|none|Конец события|

<h2 id="tocS_EventResponseDto">EventResponseDto</h2>
<!-- backwards compatibility -->
<a id="schemaeventresponsedto"></a>
<a id="schema_EventResponseDto"></a>
<a id="tocSeventresponsedto"></a>
<a id="tocseventresponsedto"></a>

```json
{
  "id": 0,
  "title": "string",
  "description": "string",
  "startAt": "2019-08-24T14:15:22Z",
  "endAt": "2019-08-24T14:15:22Z"
}

```

DTO выходной модели события

### Properties

|Name|Type|Required|Restrictions|Description|
|---|---|---|---|---|
|id|integer(int32)|false|none|Id события|
|title|string¦null|true|none|Название события|
|description|string¦null|true|none|Описание события|
|startAt|string(date-time)|false|none|Начало события|
|endAt|string(date-time)|false|none|Конец события|

<h2 id="tocS_EventResponseDtoApiResult">EventResponseDtoApiResult</h2>
<!-- backwards compatibility -->
<a id="schemaeventresponsedtoapiresult"></a>
<a id="schema_EventResponseDtoApiResult"></a>
<a id="tocSeventresponsedtoapiresult"></a>
<a id="tocseventresponsedtoapiresult"></a>

```json
{
  "data": {
    "id": 0,
    "title": "string",
    "description": "string",
    "startAt": "2019-08-24T14:15:22Z",
    "endAt": "2019-08-24T14:15:22Z"
  }
}

```

Класс результата с данными полученными в результате выполнения запроса

### Properties

|Name|Type|Required|Restrictions|Description|
|---|---|---|---|---|
|data|[EventResponseDto](#schemaeventresponsedto)|true|none|DTO выходной модели события|

<h2 id="tocS_EventResponseDtoListApiResult">EventResponseDtoListApiResult</h2>
<!-- backwards compatibility -->
<a id="schemaeventresponsedtolistapiresult"></a>
<a id="schema_EventResponseDtoListApiResult"></a>
<a id="tocSeventresponsedtolistapiresult"></a>
<a id="tocseventresponsedtolistapiresult"></a>

```json
{
  "data": [
    {
      "id": 0,
      "title": "string",
      "description": "string",
      "startAt": "2019-08-24T14:15:22Z",
      "endAt": "2019-08-24T14:15:22Z"
    }
  ]
}

```

Класс результата с данными полученными в результате выполнения запроса

### Properties

|Name|Type|Required|Restrictions|Description|
|---|---|---|---|---|
|data|[[EventResponseDto](#schemaeventresponsedto)]¦null|true|none|Результат работы запроса|

<h2 id="tocS_ProblemDetails">ProblemDetails</h2>
<!-- backwards compatibility -->
<a id="schemaproblemdetails"></a>
<a id="schema_ProblemDetails"></a>
<a id="tocSproblemdetails"></a>
<a id="tocsproblemdetails"></a>

```json
{
  "type": "string",
  "title": "string",
  "status": 0,
  "detail": "string",
  "instance": "string",
  "property1": null,
  "property2": null
}

```

### Properties

|Name|Type|Required|Restrictions|Description|
|---|---|---|---|---|
|**additionalProperties**|any|false|none|none|
|type|string¦null|false|none|none|
|title|string¦null|false|none|none|
|status|integer(int32)¦null|false|none|none|
|detail|string¦null|false|none|none|
|instance|string¦null|false|none|none|

