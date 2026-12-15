using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gaeco.MapViewer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GraphProjection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "consumer_checkpoint");

            migrationBuilder.DropTable(
                name: "projected_node");

            migrationBuilder.DropTable(
                name: "projected_relation");

            // The markers are derived from the graph projection, which starts anew with these tables;
            // the uuid columns change type, which needs a cast.
            migrationBuilder.Sql("DELETE FROM buildinglocation;");

            migrationBuilder.DropPrimaryKey(
                name: "PK_buildinglocation",
                table: "buildinglocation");

            migrationBuilder.DropColumn(
                name: "properties",
                table: "buildinglocation");

            migrationBuilder.Sql("ALTER TABLE buildinglocation ALTER COLUMN use_case_id TYPE uuid USING use_case_id::uuid;");

            migrationBuilder.AlterColumn<string>(
                name: "classification_identifier",
                table: "buildinglocation",
                type: "text",
                nullable: false,
                collation: "C",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "address_id",
                table: "buildinglocation",
                type: "text",
                nullable: false,
                collation: "C",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "id",
                table: "buildinglocation",
                type: "text",
                nullable: false,
                collation: "C",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_buildinglocation",
                table: "buildinglocation",
                columns: new[] { "use_case_id", "id" });

            migrationBuilder.CreateTable(
                name: "access_checkpoint",
                columns: table => new
                {
                    topic = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    partition = table.Column<int>(type: "integer", nullable: false),
                    next_offset = table.Column<long>(type: "bigint", nullable: false),
                    topic_id = table.Column<string>(type: "text", nullable: true),
                    generation = table.Column<long>(type: "bigint", nullable: false),
                    rebuilding = table.Column<bool>(type: "boolean", nullable: false),
                    consumer_group = table.Column<string>(type: "text", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_checkpoint", x => new { x.topic, x.partition });
                });

            migrationBuilder.CreateTable(
                name: "access_classification_rights",
                columns: table => new
                {
                    use_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    classification_identifier = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    properties = table.Column<string>(type: "jsonb", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    content_hash = table.Column<string>(type: "text", nullable: false),
                    generation = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_classification_rights", x => new { x.use_case_id, x.user_group_id, x.classification_identifier });
                });

            migrationBuilder.CreateTable(
                name: "access_classification_rights_rebuild",
                columns: table => new
                {
                    use_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    classification_identifier = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    content_hash = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_classification_rights_rebuild", x => new { x.use_case_id, x.user_group_id, x.classification_identifier });
                });

            migrationBuilder.CreateTable(
                name: "access_user_group",
                columns: table => new
                {
                    user_group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    path = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    content_hash = table.Column<string>(type: "text", nullable: false),
                    generation = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_user_group", x => x.user_group_id);
                });

            migrationBuilder.CreateTable(
                name: "access_user_group_rebuild",
                columns: table => new
                {
                    user_group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content_hash = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_user_group_rebuild", x => x.user_group_id);
                });

            migrationBuilder.CreateTable(
                name: "graph_batch",
                columns: table => new
                {
                    use_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    batch_id = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    app = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    source = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    nodes = table.Column<int>(type: "integer", nullable: false),
                    relations = table.Column<int>(type: "integer", nullable: false),
                    conflicts = table.Column<int>(type: "integer", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    generation = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_graph_batch", x => new { x.use_case_id, x.batch_id });
                });

            migrationBuilder.CreateTable(
                name: "graph_checkpoint",
                columns: table => new
                {
                    topic = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    partition = table.Column<int>(type: "integer", nullable: false),
                    next_offset = table.Column<long>(type: "bigint", nullable: false),
                    topic_id = table.Column<string>(type: "text", nullable: true),
                    generation = table.Column<long>(type: "bigint", nullable: false),
                    rebuilding = table.Column<bool>(type: "boolean", nullable: false),
                    consumer_group = table.Column<string>(type: "text", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_graph_checkpoint", x => new { x.topic, x.partition });
                });

            migrationBuilder.CreateTable(
                name: "graph_node",
                columns: table => new
                {
                    use_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    node_id = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    classification = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    status = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false),
                    property_values = table.Column<string>(type: "jsonb", nullable: false),
                    sources = table.Column<string>(type: "jsonb", nullable: false),
                    archived_by = table.Column<string>(type: "text", nullable: true, collation: "C"),
                    archived_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    archived_cause = table.Column<string>(type: "text", nullable: true),
                    caused_by = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    generation = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_graph_node", x => new { x.use_case_id, x.node_id });
                });

            migrationBuilder.CreateTable(
                name: "graph_node_rebuild",
                columns: table => new
                {
                    use_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    node_id = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    content_hash = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_graph_node_rebuild", x => new { x.use_case_id, x.node_id });
                });

            migrationBuilder.CreateTable(
                name: "graph_relation",
                columns: table => new
                {
                    use_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    predicate = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    @object = table.Column<string>(name: "object", type: "text", nullable: false, collation: "C"),
                    version = table.Column<long>(type: "bigint", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    generation = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_graph_relation", x => new { x.use_case_id, x.subject, x.predicate, x.@object });
                });

            migrationBuilder.CreateTable(
                name: "graph_relation_rebuild",
                columns: table => new
                {
                    use_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subject = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    predicate = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    @object = table.Column<string>(name: "object", type: "text", nullable: false, collation: "C"),
                    content_hash = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_graph_relation_rebuild", x => new { x.use_case_id, x.subject, x.predicate, x.@object });
                });

            migrationBuilder.CreateTable(
                name: "usecase_checkpoint",
                columns: table => new
                {
                    topic = table.Column<string>(type: "text", nullable: false, collation: "C"),
                    partition = table.Column<int>(type: "integer", nullable: false),
                    next_offset = table.Column<long>(type: "bigint", nullable: false),
                    topic_id = table.Column<string>(type: "text", nullable: true),
                    generation = table.Column<long>(type: "bigint", nullable: false),
                    rebuilding = table.Column<bool>(type: "boolean", nullable: false),
                    consumer_group = table.Column<string>(type: "text", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usecase_checkpoint", x => new { x.topic, x.partition });
                });

            migrationBuilder.CreateTable(
                name: "usecase_use_case",
                columns: table => new
                {
                    use_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    content_hash = table.Column<string>(type: "text", nullable: false),
                    generation = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usecase_use_case", x => x.use_case_id);
                });

            migrationBuilder.CreateTable(
                name: "usecase_use_case_rebuild",
                columns: table => new
                {
                    use_case_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content_hash = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usecase_use_case_rebuild", x => x.use_case_id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_buildinglocation_use_case_id_address_id",
                table: "buildinglocation",
                columns: new[] { "use_case_id", "address_id" });

            migrationBuilder.CreateIndex(
                name: "IX_access_classification_rights_classification_identifier",
                table: "access_classification_rights",
                column: "classification_identifier");

            migrationBuilder.CreateIndex(
                name: "IX_access_user_group_path",
                table: "access_user_group",
                column: "path");

            migrationBuilder.CreateIndex(
                name: "IX_graph_node_use_case_id_classification",
                table: "graph_node",
                columns: new[] { "use_case_id", "classification" });

            migrationBuilder.CreateIndex(
                name: "IX_graph_relation_use_case_id_object",
                table: "graph_relation",
                columns: new[] { "use_case_id", "object" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "access_checkpoint");

            migrationBuilder.DropTable(
                name: "access_classification_rights");

            migrationBuilder.DropTable(
                name: "access_classification_rights_rebuild");

            migrationBuilder.DropTable(
                name: "access_user_group");

            migrationBuilder.DropTable(
                name: "access_user_group_rebuild");

            migrationBuilder.DropTable(
                name: "graph_batch");

            migrationBuilder.DropTable(
                name: "graph_checkpoint");

            migrationBuilder.DropTable(
                name: "graph_node");

            migrationBuilder.DropTable(
                name: "graph_node_rebuild");

            migrationBuilder.DropTable(
                name: "graph_relation");

            migrationBuilder.DropTable(
                name: "graph_relation_rebuild");

            migrationBuilder.DropTable(
                name: "usecase_checkpoint");

            migrationBuilder.DropTable(
                name: "usecase_use_case");

            migrationBuilder.DropTable(
                name: "usecase_use_case_rebuild");

            migrationBuilder.Sql("DELETE FROM buildinglocation;");

            migrationBuilder.DropPrimaryKey(
                name: "PK_buildinglocation",
                table: "buildinglocation");

            migrationBuilder.DropIndex(
                name: "IX_buildinglocation_use_case_id_address_id",
                table: "buildinglocation");

            migrationBuilder.AlterColumn<string>(
                name: "classification_identifier",
                table: "buildinglocation",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldCollation: "C");

            migrationBuilder.Sql("ALTER TABLE buildinglocation ALTER COLUMN address_id TYPE uuid USING address_id::uuid;");

            migrationBuilder.Sql("ALTER TABLE buildinglocation ALTER COLUMN id TYPE uuid USING id::uuid;");

            migrationBuilder.AlterColumn<string>(
                name: "use_case_id",
                table: "buildinglocation",
                type: "text",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "properties",
                table: "buildinglocation",
                type: "jsonb",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_buildinglocation",
                table: "buildinglocation",
                column: "id");

            migrationBuilder.CreateTable(
                name: "consumer_checkpoint",
                columns: table => new
                {
                    consumer_group = table.Column<string>(type: "text", nullable: false),
                    topic = table.Column<string>(type: "text", nullable: false),
                    partition = table.Column<int>(type: "integer", nullable: false),
                    next_offset = table.Column<long>(type: "bigint", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_consumer_checkpoint", x => new { x.consumer_group, x.topic, x.partition });
                });

            migrationBuilder.CreateTable(
                name: "projected_node",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    classification_identifier = table.Column<string>(type: "text", nullable: false),
                    properties = table.Column<string>(type: "jsonb", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    use_case_id = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_projected_node", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "projected_relation",
                columns: table => new
                {
                    subject_id = table.Column<Guid>(type: "uuid", nullable: false),
                    property_uri = table.Column<string>(type: "text", nullable: false),
                    object_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_projected_relation", x => new { x.subject_id, x.property_uri, x.object_id });
                });

            migrationBuilder.CreateIndex(
                name: "IX_projected_node_classification_identifier",
                table: "projected_node",
                column: "classification_identifier");

            migrationBuilder.CreateIndex(
                name: "IX_projected_relation_object_id",
                table: "projected_relation",
                column: "object_id");
        }
    }
}
