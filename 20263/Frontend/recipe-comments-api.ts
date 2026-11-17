/**
 * Cliente frontend para recetas y comentarios.
 *
 * Uso:
 *   const api = new RecipeCommentsApi('https://localhost:5001');
 *   const comments = await api.getComments(recipeId);
 *   await api.addComment(recipeId, 'Mi comentario', token);
 */

export interface RecipeComment {
  id: number;
  text: string;
  createdAtUtc: string;
  userId: string;
  userName: string;
  displayName: string | null;
}

export interface RecipeCommentCreate {
  text: string;
}

export interface RecipeIngredient {
  ingredientId: number;
  ingredientName: string;
  quantity: number;
  unit: string;
}

export interface Recipe {
  id: number;
  name: string;
  description: string | null;
  createdAtUtc: string;
  ingredients: RecipeIngredient[];
  categoryIds: number[];
  comments: RecipeComment[];
}

export class RecipeCommentsApi {
  private readonly baseUrl: string;

  constructor(baseUrl: string) {
    this.baseUrl = baseUrl.replace(/\/$/, '');
  }

  async getRecipe(recipeId: number): Promise<Recipe> {
    return this.request<Recipe>(`/api/Recipes/${recipeId}`);
  }

  async getComments(recipeId: number): Promise<RecipeComment[]> {
    return this.request<RecipeComment[]>(`/api/Recipes/${recipeId}/comments`);
  }

  async addComment(
    recipeId: number,
    text: string,
    accessToken: string
  ): Promise<RecipeComment> {
    const normalizedText = text.trim();

    if (normalizedText.length === 0) {
      throw new Error('El comentario no puede estar vacío.');
    }

    if (normalizedText.length > 1000) {
      throw new Error('El comentario no puede superar los 1000 caracteres.');
    }

    return this.request<RecipeComment>(
      `/api/Recipes/${recipeId}/comments`,
      {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${accessToken}`
        },
        body: JSON.stringify({ text: normalizedText } satisfies RecipeCommentCreate)
      }
    );
  }

  private async request<T>(path: string, init?: RequestInit): Promise<T> {
    const response = await fetch(`${this.baseUrl}${path}`, {
      ...init,
      headers: {
        Accept: 'application/json',
        ...init?.headers
      }
    });

    if (!response.ok) {
      let detail = '';

      try {
        detail = await response.text();
      } catch {
        // La respuesta puede no tener cuerpo.
      }

      switch (response.status) {
        case 401:
          throw new Error('La sesión ha caducado o no está autenticada.');
        case 404:
          throw new Error('La receta no existe.');
        case 400:
          throw new Error(detail || 'Los datos enviados no son válidos.');
        default:
          throw new Error(detail || `Error HTTP ${response.status}.`);
      }
    }

    return response.json() as Promise<T>;
  }
}

/**
 * Formatea el nombre visible del autor del comentario.
 * Se prioriza DisplayName y se usa UserName como alternativa.
 */
export function getCommentAuthorName(comment: RecipeComment): string {
  return comment.displayName?.trim() || comment.userName;
}

/**
 * Ejemplo de integración en una vista:
 *
 * const api = new RecipeCommentsApi(import.meta.env.VITE_API_URL);
 * const comments = await api.getComments(recipeId);
 *
 * await api.addComment(recipeId, commentText, token);
 *
 * comments.map(comment => ({
 *   author: getCommentAuthorName(comment),
 *   text: comment.text,
 *   date: new Date(comment.createdAtUtc)
 * }));
 */
