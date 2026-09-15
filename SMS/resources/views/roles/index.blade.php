@extends('layouts.app')

@section('content')

<div class="container-fluid">
    <div class="row">
        @include('layouts.left-menu')

        <div class="col mt-3">
            <p class="fw-bold" style="font-size: 20px">@lang('localizationkeys.Roles')</p>

            @if (session('success'))
                <div class="alert alert-success">{{ session('success') }}</div>
            @endif

            <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">

                <div class="d-flex justify-content-end align-items-center">
                    <a href="{{ route('roles.create') }}" class="btn btn-outline-primary mb-3">
                        Add Role
                    </a>
                </div>

                <div class="bg-white card border shadow-sm p-3 mt-3">
                    <div class=" card-body table-responsive">
                    <table class="table ">
                        <thead>
                        <tr>
                            <th>@lang('localizationkeys.No')</th>
                            <th>@lang('localizationkeys.RoleName')</th>
                            <th>@lang('localizationkeys.GuardName')</th>
                            <th>@lang('localizationkeys.IsSystemAdmin')</th> 
                            <th>@lang('localizationkeys.Actions')</th>
                        </tr>
                    </thead>

                    <tbody>
                        @foreach ($roles as $index => $role)
                            <tr>
                                <td>{{ $roles->firstItem() + $index }}</td>
                                <td>{{ $role->name }}</td>
                                <td>{{ $role->guard_name }}</td>

                                {{-- Is Admin Column --}}
                                <td>
                                    @if ($role->is_system_admin == 1)
                                        <span class="badge bg-success">True</span>
                                    @else
                                        <span class="badge bg-secondary">False</span>
                                    @endif
                                </td>

                                <td>
                                    <a href="{{ route('roles.edit', $role->id) }}"
                                       class="btn btn-sm btn-outline-primary">
                                        @lang('localizationkeys.Edit')
                                    </a>

                                
                                        <button class="btn btn-sm btn-outline-danger"
                                                data-bs-toggle="modal"
                                                data-bs-target="#deleteModal{{ $role->id }}">
                                            @lang('localizationkeys.Delete')
                                        </button>
                                  

                                     {{-- @if ($role->is_system_admin != 1)
                                       <a href="{{ route('roles.edit', $role->id) }}"
                                       class="btn btn-sm btn-outline-primary">
                                        Edit
                                    </a>

                                    @endif --}}
                                </td>
                            </tr>

                            <!-- DELETE CONFIRMATION MODAL -->
                            <div class="modal fade" id="deleteModal{{ $role->id }}" tabindex="-1">
                                <div class="modal-dialog modal-dialog-centered">
                                    <div class="modal-content">

                                        <div class="modal-header">
                                            <h5 class="modal-title"><strong>@lang('localizationkeys.DeleteConfirmation')</strong></h5>
                                            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                                        </div>

                                        <div class="modal-body">
                                           @lang('localizationkeys.DeleteConfirmationModal') <strong>{{ $role->name }}</strong> role?                                            
                                        </div>

                                        <div class="modal-footer">
                                            <button type="button" class="btn btn-outline-secondary"
                                                    data-bs-dismiss="modal">@lang('localizationkeys.ModalCancel')</button>

                                            <form action="{{ route('roles.destroy', $role->id) }}"
                                                  method="POST" class="d-inline">
                                                @csrf
                                                @method('DELETE')
                                                <button type="submit" class="btn btn btn-outline-danger">
                                                    <i class="bi bi-check2"></i>@lang('localizationkeys.Delete')
                                                </button>
                                            </form>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <!-- END MODAL -->

                        @endforeach
                    </tbody>
                </table>
                </div>
                <div class="mt-3">
                    {{ $roles->links() }}
            </div>
        </div>
    </div>
</div>

@endsection
