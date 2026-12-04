export async function request(path, { method = 'GET', body, token } = {}) {
  const headers = {}
  if (body !== undefined) headers['Content-Type'] = 'application/json'
  if (token) headers.Authorization = `Bearer ${token}`

  const response = await fetch(path, {
    method,
    headers,
    body: body !== undefined ? JSON.stringify(body) : undefined,
  })

  if (response.status === 204) {
    return null
  }

  const data = await response.json().catch(() => null)

  if (!response.ok) {
    // The API answers errors with RFC 9457 problem details; "detail" holds the user-facing message.
    const error = new Error(data?.detail ?? `Error ${response.status} en ${method} ${path}`)
    error.status = response.status
    error.path = path
    throw error
  }

  return data
}
